using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyOutOfBounds : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    private float topbound = 30;
    private float lowerbound = -10;

    // Update is called once per frame
    void Update()
    {
        if (transform.position.z > topbound)
         {
            Destroy(gameObject); 
         }
         
         else if (transform.position.z < lowerbound)
         {
            Destroy(gameObject);
         }
    }


}
