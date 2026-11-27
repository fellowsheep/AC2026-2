using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TesteBehavior : MonoBehaviour
{

    float yAngle = 180.0f;
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.LeftArrow))
        {
            //Debug.Log("entrou e o angulo é");
            yAngle += 10.0f;
            Quaternion quat = Quaternion.Euler(0, yAngle, 0);
            //rb.MoveRotation(quat);
            //mainObject.transform.localRotation = quat;
            transform.Rotate(new Vector3(0.0f, 10.0f, 0.0f), Space.Self);

        }
        if (Input.GetKeyDown(KeyCode.RightArrow))
        {
            //Debug.Log("entrou e o angulo é");
            yAngle += -10.0f;
            Quaternion quat = Quaternion.Euler(0, yAngle, 0);
            //rb.MoveRotation(quat);
            //mainObject.transform.localRotation = quat;
            transform.Rotate(new Vector3(0.0f, -10.0f, 0.0f), Space.Self);

        }
        
    }
}
