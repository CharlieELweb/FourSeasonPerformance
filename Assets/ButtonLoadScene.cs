using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonLoadScene : MonoBehaviour
{
    public void LoadSceneByName(string name)
    {
        SceneLoader.Instance.LoadSceneByName(name);
    }
}
