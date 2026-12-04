using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class TitleCrowController : MonoBehaviour
{
    Animation anim;
    [SerializeField]private int Sec;

    private void Awake()
    {
        anim = gameObject.transform.GetChild(0).GetComponent<Animation>();
        StartCoroutine(WaitforCrow());
    }

    IEnumerator WaitforCrow()
    {
        yield return new WaitForSeconds(Sec);
        gameObject.transform.GetChild(0).gameObject.SetActive(true);
        Invoke("StartPeaking", 1.3f);
    }
    public void StartPeaking()
    {
        anim.clip = anim.GetClip("CrowPeak");
        anim.Play();
    }

    public void Run()
    {
        anim.clip = anim.GetClip("CrowDisappear");
        Audiomanager.instance.PlaySFXName("Crow");
        anim.Play();
        Invoke("CleanUp", 0.7f);
    }

    public void CleanUp()
    {
        anim.clip = anim.GetClip("CrowAppear");
        gameObject.transform.GetChild(0).gameObject.SetActive(false);
        StartCoroutine(WaitforCrow());
    }
}
