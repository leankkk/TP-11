using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IntroColisiones : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        
    }
    void Update() {
        
    }

void OnCollisionEnter(Collision col)
    { 
        Debug.Log("Hubo Una colision con " + col.contacts[0].point);
        Destroy(col.gameObject, 3f);
    }
}
