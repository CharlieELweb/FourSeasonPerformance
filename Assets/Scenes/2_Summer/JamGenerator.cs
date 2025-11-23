using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class JamGenerator : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip[] jamSound;
    [SerializeField] GameObject jam;
    void Awake()
    {
        audioSource = GetComponent<AudioSource>();
    }
    void PlaySound()
    {
        audioSource.PlayOneShot(jamSound[Random.Range(0, jamSound.Length)]);
    }
    void generateJam()
    {
        if(jam == null)
        {
            Debug.LogError("[ERROR] jam prefab is empty in " + gameObject);
            return;
        }
        Invoke("PlaySound", 1f);
        GameManagerSummer.Instance.SuccessCount++;
        Instantiate(jam, transform.position, transform.rotation);
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && GameManagerSummer.Instance.SuccessCount < 5 && !GameManagerSummer.Instance.isEnd)
        {
            generateJam();
        }
    }
}
