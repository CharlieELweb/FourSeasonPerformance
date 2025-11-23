using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JamGenerator : MonoBehaviour
{
    [SerializeField] GameObject jam;
    void generateJam()
    {
        if(jam == null)
        {
            Debug.LogError("[ERROR] jam prefab is empty in " + gameObject);
            return;
        }
        GameManagerSummer.Instance.SuccessCount++;
        Instantiate(jam, transform.position, transform.rotation);
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space))
        {
            generateJam();
        }
    }
}
