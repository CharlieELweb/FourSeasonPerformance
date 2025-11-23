using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManagerSummer : MonoBehaviour
{
    private AudioSource audioSource;
    [SerializeField] private AudioClip winSound, loseSound;
    [SerializeField] private GameObject winParticle, loseParticle;
    public int SuccessCount = 0;
    private bool isEnd = false;
    public Animator endAnimation;
    public static GameManagerSummer Instance {get; private set;}
    void Awake()
    {
        if(Instance == null)
        {
            Instance = this;
        }
        else
        {
            Destroy(gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        audioSource = GetComponent<AudioSource>();
        isEnd = false;
        SuccessCount = 0;
    }

    // Update is called once per frame
    void Update()
    {

        if(Input.GetKeyDown(KeyCode.E))
        {
            if(isEnd)
            {
                SceneLoader.Instance.LoadSceneByName("Main");
            }
            else
            {
                isEnd = true;
                if(SuccessCount >= 5)
                {
                    audioSource.PlayOneShot(winSound);
                    Instantiate(winParticle);
                    endAnimation.Play("SummerEnd");
                }
                else
                {
                    audioSource.PlayOneShot(loseSound);
                    Instantiate(loseParticle);
                }
                
            }
            
        }
    }
}
