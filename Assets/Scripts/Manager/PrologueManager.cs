using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
[System.Serializable]
class ComicAudio
{
    public int CutIdx;
    public string AudioName;
}
[System.Serializable]
class Cuts
{
    public List<Transform> CutTrans = new List<Transform>();
}
public class PrologueManager : MonoBehaviour
{
    private Transform ComicPar;
    [SerializeField] float ScrollSpeed;
    [SerializeField]List<Cuts> Pages;
    [SerializeField]List<ComicAudio> Audios;
    [SerializeField]int Pageidx;
    [SerializeField]int Cutidx;
    int Clickidx;
    int Audiopointer;
    
    private void Start()
    {
        ComicPar = UImanager.instance.UIs[0].transform;
        for (int i = 0; i < ComicPar.childCount; i++)
        {
            Transform page = ComicPar.GetChild(i);
            Cuts cut = new Cuts();
            for (int j = 0; j < page.childCount; j++)
            {
                cut.CutTrans.Add(page.GetChild(j));
            }
            Pages.Add(cut);
        }
        Audiomanager.instance.PlaySFXName("Paper");
        Next();
        StartCoroutine(PageScroller());
    }


    public void Next()
    {
        if(Pageidx == Pages.Count - 1 && Cutidx == Pages[Pageidx].CutTrans.Count)
        {
            Audiomanager.instance.PlayBGM(0);
            if(Scenemanager.instance.IsFading == false)Scenemanager.instance.FadeOutAndChangeScene("Farm");
            return;
        }
        if (Audiopointer < Audios.Count && Clickidx == Audios[Audiopointer].CutIdx)
        {
            Audiomanager.instance.PlaySFXName(Audios[Audiopointer].AudioName);
            ++Audiopointer;
        }
        ++Clickidx;
        if (Pageidx < Pages.Count && Cutidx < Pages[Pageidx].CutTrans.Count) ++Cutidx;
        else if (Pageidx < Pages.Count) {
            for (int i = 0; i <     Pages[Pageidx].CutTrans.Count; i++)
            {
                Pages[Pageidx].CutTrans[i].gameObject.SetActive(false);
            }
            ++Pageidx; Cutidx = 0; return; 
        }

        Pages[Pageidx].CutTrans[Cutidx - 1].gameObject.SetActive(true);
    }

    IEnumerator PageScroller()
    {
        while (true)
        {
            yield return new WaitForSeconds(ScrollSpeed);
            Next();
        }
    }
}
