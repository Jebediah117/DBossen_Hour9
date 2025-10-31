using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RTriggerScript : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    void OnTriggerEnter(Collider RTrigger)
    {
        Debug.Log(RTrigger.gameObject.name + "has entered RTrigger");
    }
    void OnTriggerStay(Collider RTrigger)
    {
        Debug.Log(RTrigger.gameObject.name + "remains in RTrigger");
    }
    void OnTriggerExit(Collider RTrigger)
    {
        Debug.Log(RTrigger.gameObject.name + "exits RTrigger");
    }


}

