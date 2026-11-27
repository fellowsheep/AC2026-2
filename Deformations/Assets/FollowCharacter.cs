using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowCharacter : MonoBehaviour
{
    public SkinnedMeshRenderer cube;
    float offset;
    // Start is called before the first frame update
    void Start()
    {
        Vector3 center = cube.bounds.center;
        transform.LookAt(center);
        offset = Vector3.Distance(center, transform.position);
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 center = cube.bounds.center;
        
        float actualOffset = Vector3.Distance(center, transform.position);
        float tolerated = 0.2f * offset;
        if (actualOffset >= offset + tolerated || actualOffset <= offset - tolerated)
        {
            transform.LookAt(center);
            float d = actualOffset - offset;
            transform.position = transform.position + transform.forward * d;
            
        }
    }
}
