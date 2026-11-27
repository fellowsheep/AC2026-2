using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BonesManager : MonoBehaviour
{

    public List<GameObject> gameObjects = new List<GameObject>();
    public Rigidbody mainRB;
    public GameObject mainObject;
    float yAngle;
    Vector3 offsets;

    Transform iniObj, iniRB;
    Vector3 forward;
    public GameObject frontRB;

    void Start()
    {

        //for (int i = 0; i < gameObjects.Count; i++)
        //{
        //    GameObject goi = gameObjects[i];

        //    //Conecta ao rigid body central 
        //    Rigidbody rb = goi.GetComponent<Rigidbody>();
        //    SpringJoint joint = mainRB.gameObject.AddComponent<SpringJoint>() as SpringJoint;
        //    joint.connectedBody = rb;
        //}

        for (int i = 0; i < gameObjects.Count; i++)
        {

            GameObject goi = gameObjects[i];

            for (int j = 0; j < gameObjects.Count; j++)
            {
                GameObject goj = gameObjects[j];
                if (goi != goj)
                {
                    Rigidbody rb = goj.GetComponent<Rigidbody>();
                    SpringJoint joint = goi.AddComponent<SpringJoint>() as SpringJoint;
                    joint.connectedBody = rb;

                }
            }
        }
        yAngle = mainObject.transform.rotation.eulerAngles.y;
        offsets = Vector3.zero;

        iniObj.transform.position = mainObject.transform.position;
        iniObj.transform.rotation = mainObject.transform.rotation;
        iniRB.transform.rotation = mainRB.transform.rotation;
        iniRB.transform.position = mainRB.transform.position;

        forward = frontRB.transform.position - mainObject.transform.position;

    }

    // Update is called once per frame

    Vector3 m_EulerAngleVelocity;
    public SkinnedMeshRenderer cube;
    void Update()
    {
        //mainObject.transform.position = 
        
        //Mesh mesh = new Mesh();
        //skinnedMeshRenderer.BakeMesh(mesh, true);
        Vector3 center = cube.bounds.center;
        //mainObject.transform.position = center;
        //mainObject.transform.rotation = skinnedMeshRenderer.transform.rotation;
        forward = frontRB.transform.position - center;

        if (Input.GetKeyDown(KeyCode.Space))
        {
            mainRB.AddForce(new Vector3(0.0f,3500.0f,0.0f));

        }
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            //Debug.Log("entrou e o angulo é");
            yAngle += 10.0f;
            Quaternion quat = Quaternion.Euler(0, yAngle, 0);
            //rb.MoveRotation(quat);
            //mainObject.transform.localRotation = quat;
            
            //mainObject.transform.Rotate(new Vector3(0.0f,10.0f,0.0f),Space.Self);
            mainObject.transform.RotateAround(mainRB.transform.position, mainObject.transform.up, -10.0f);
            //rb.AddTorque(500000000 * rb.transform.up);
            //Set the angular velocity of the Rigidbody (rotating around the Y axis, 100 deg/sec)
            //m_EulerAngleVelocity = new Vector3(0, 10, 0);
            //Quaternion deltaRotation = Quaternion.Euler(m_EulerAngleVelocity);
            //rb.MoveRotation(rb.rotation * deltaRotation);

        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            //Debug.Log("entrou e o angulo é");
            yAngle += -10.0f;
            Quaternion quat = Quaternion.Euler(0, yAngle, 0);
            //rb.MoveRotation(quat);
            //mainObject.transform.localRotation = quat;
           
            //mainObject.transform.Rotate(new Vector3(0.0f, -10.0f, 0.0f), Space.Self);
            mainObject.transform.RotateAround(mainRB.transform.position, mainObject.transform.up, 10.0f);
            //rb.AddTorque(5000 * rb.transform.up);

        }
        if (Input.GetKeyDown(KeyCode.UpArrow))
        {
            //Debug.Log("entrou e o angulo é");
            mainRB.AddForce(1000.0f * (forward.normalized + 1.0f * mainObject.transform.up));
           // offsets = mainRB.transform.position - offsets;
            //mainObject.transform.position += offsets;

        }
        if (Input.GetKeyDown(KeyCode.DownArrow))
        {
            //Debug.Log("entrou e o angulo é");
            mainRB.AddForce(1000.0f * (-forward.normalized + 1.0f * mainObject.transform.up));
            // offsets = mainRB.transform.position - offsets;
            //mainObject.transform.position += offsets;

        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            //Debug.Log("entrou e o angulo é");
            mainObject.transform.position = iniObj.transform.position;
            mainObject.transform.rotation = iniObj.transform.rotation;
            mainRB.transform.position = iniRB.transform.position;
            mainRB.transform.rotation =iniRB.transform.rotation;
            // mainObject.transform.position += offsets;

        }

        
    }
}
