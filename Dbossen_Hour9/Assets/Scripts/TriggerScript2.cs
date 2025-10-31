using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TriggerScript2 : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }


    void OnTriggerEnter(Collider LTrigger)
    {
        Debug.Log(LTrigger.gameObject.name + "has entered LTrigger");
    }
    void OnTriggerStay(Collider LTrigger)
    {
        Debug.Log(LTrigger.gameObject.name + "remains in LTrigger");
    }
    void OnTriggerExit(Collider LTrigger)
    {
        Debug.Log(LTrigger.gameObject.name + "exits LTrigger");
    }



 
   
    
}
