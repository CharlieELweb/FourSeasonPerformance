using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ParticleGenerator : MonoBehaviour
{
    [SerializeField] GameObject perfectParticle, missParticle;
    void generatePerfectParticle()
    {
        if(perfectParticle == null)
        {
            Debug.LogError("[ERROR] perfectParticle prefab is empty in " + gameObject);
            return;
        }
        Instantiate(perfectParticle, transform.position, transform.rotation);
    }

    void generateMissParticle()
    {
        if(missParticle == null)
        {
            Debug.LogError("[ERROR] missParticle prefab is empty in " + gameObject);
            return;
        }
        Instantiate(missParticle, this.transform);
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            generatePerfectParticle();
        } 
        else if(Input.GetKeyDown(KeyCode.B))
        {
            generateMissParticle();
        }
    }
}
