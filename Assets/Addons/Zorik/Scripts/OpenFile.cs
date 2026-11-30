using UnityEngine;

public class OpenFile : MonoBehaviour
{
    public Animator anim;
    public Animator anim2;
    public GameObject fadePanel;
    public float second = 1;

    public void Click()
    {
        if (second <= 0.3)
        {
            anim.Play("Open");
            anim2.SetBool("New Bool", true);
            fadePanel.SetActive(true);
        }
        else
        {
            second = 0;
        }
    }

    public void Update()
    {
        second += Time.deltaTime;
    }
    
    public void Delete()
    {
        Destroy(gameObject);
    }
}
