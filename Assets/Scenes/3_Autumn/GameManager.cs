using System.Collections;
using System.Collections.Generic;
using DG.Tweening;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    
    private AudioSource audioSource;
    [SerializeField] private AudioClip winSound, loseSound;
    [SerializeField] private GameObject winParticle, loseParticle;
    public Animator endAnimation;
    [SerializeField] private float maxMovingSpeed = 15f;
    public int grapeLeft = 15;
    public int grapeSuccess = 0;
    public float movingSpeed = 0f;
    public bool isOn = true;
    public bool gameEnd = false;
    public static GameManager Instance { get; private set; }
    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(this.gameObject);
        }
        else
        {
            Instance = this;
            // DontDestroyOnLoad(this.gameObject);
        }
    }
    // Start is called before the first frame update
    void Start()
    {
        isOn = true;
        audioSource = GetComponent<AudioSource>();
    }
    void CheckWin()
    {
        if(grapeSuccess >= 10)
        {
            audioSource.PlayOneShot(winSound);
            Instantiate(winParticle, transform);
        }
        else
        {
            audioSource.PlayOneShot(loseSound);
            Instantiate(loseParticle, transform);
        }
    }
    void GameEnd()
    {
        isOn = false;
        endAnimation.Play("EndCameraAni");
        Invoke("CheckWin", 3f);
    }

    // Update is called once per frame
    void Update()
    {
        if(!gameEnd && grapeLeft > 0 && grapeSuccess >= 10)
        {
            gameEnd = true;
            GameEnd();
        }
        if(!gameEnd && grapeLeft == 0)
        {
            gameEnd = true;
            Invoke("GameEnd", 4f);
        }
        if(gameEnd)
        {
            if(Input.GetKeyDown(KeyCode.E))
            {
                SceneLoader.Instance.LoadSceneByName("Autumn");
            }
        }
        if(isOn)
        {
            DOTween.To(() => movingSpeed, x => movingSpeed = x, maxMovingSpeed, 4f);
        }
        else
        {
            DOTween.To(() => movingSpeed, x => movingSpeed = x, 0f, 4f);
        }
    }
}
