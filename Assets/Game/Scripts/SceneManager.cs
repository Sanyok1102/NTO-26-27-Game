using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Scene : MonoBehaviour
{
    public void NextLevel(int _scenenumber)
    {
        SceneManager.LoadScene(_scenenumber);
    }
}