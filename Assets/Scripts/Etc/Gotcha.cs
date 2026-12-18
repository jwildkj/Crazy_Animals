using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
[System.Serializable]
public class GotchaPrize
{
    public Sprite Sprite;
    public string Name;
    public string Desc;
    public int Percent;
}
public class Gotcha : MonoBehaviour
{
    [SerializeField] List< GotchaPrize> prizes = new List<GotchaPrize>();
    [SerializeField] GotchaPrize FailedPrize;
    public void GotchaStart()
    {
        StartCoroutine(GotchaStartCor());
    }

    IEnumerator GotchaStartCor()
    {

        transform.GetChild(1).GetComponent<Animation>().Play("Gotcha2");
        yield return new WaitForSeconds(2);
        GameObject gotcharesult = transform.GetChild(2).gameObject;
        gotcharesult.SetActive(true);
        GameObject gotchacontent = gotcharesult.transform.GetChild(1).gameObject;
        Image img = gotchacontent.transform.GetChild(0).GetComponent<Image>();
        TextMeshProUGUI name = gotchacontent.transform.GetChild(1).GetComponent<TextMeshProUGUI>();
        TextMeshProUGUI desc = gotchacontent.transform.GetChild(2).GetComponent<TextMeshProUGUI>();
        
        int idx = Random.Range(1, 101); // 1~100
        int acc = 0;
        bool selected = false;
        for (int i = 0; i < prizes.Count; i++)
        {
            if (acc < idx && idx <= acc + prizes[i].Percent)
            {
                img.sprite = prizes[i].Sprite;
                name.text = prizes[i].Name;
                desc.text = prizes[i].Desc;
                selected = true;
                break;
            }
            else acc += prizes[i].Percent;
        }
        if(selected == false)
        {
            img.sprite = FailedPrize.Sprite;
            name.text = FailedPrize.Name;
            desc.text = FailedPrize.Desc;
        }
        yield return new WaitForSeconds(0.4f);
        gotchacontent.SetActive(true);


    }
}
