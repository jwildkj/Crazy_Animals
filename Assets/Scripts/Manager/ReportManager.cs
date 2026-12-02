using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;


public class ReportManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject reportBackground;
    [SerializeField] private GameObject reportPanel;
    [SerializeField] private List<Image> customers = new List<Image>();
    //[SerializeField] private GameObject customerImage0;
    //[SerializeField] private GameObject customerImage1;
    //[SerializeField] private GameObject customerImage2;
    [SerializeField] private TextMeshProUGUI prefectCount;
    [SerializeField] private TextMeshProUGUI failCount;
    [SerializeField] private TextMeshProUGUI trashCount;
    [SerializeField] private TextMeshProUGUI achievementRate;

    [SerializeField] private Sprite MyeongThumb;

    private void Start()
    {
        reportBackground.SetActive(false);
        reportPanel.SetActive(false);           
        
    }


    private void SetReport()
    {
        int perfect = GameManager.instance.Success;
        int fail = GameManager.instance.Fail;
        int trash = GameManager.instance.Trash;

        SetPortrait();

        SetCount(prefectCount, perfect);
        SetCount(failCount, fail);
        SetCount(trashCount, trash);

        SetAchievement(perfect, fail);
        //float achievement = (float)perfect / (perfect + fail) * 100;
        //string str_achievement = achievement.ToString("#.#");
        //achievementRate.text = ": " + str_achievement + "%";
    }

    private void SetPortrait()
    {
        EventData[] eventData = GameManager.instance.Days[DataManager.instance.Day].Events;
        Sprite customer= null;

        for(int i = 0; i < eventData.Length; ++i)
        {
            CustomerData[] customerData = eventData[i].Customers;
            for (int j = 0; j < customerData.Length; j++)
            {
                if (customerData[j] != null)
                {
                    if (customerData[j].name == "¸íÀÎ" || customers[j].name == "¸íÀç")
                    {
                        customer = MyeongThumb;
                        break;
                    }
                    customer = customerData[j].Subnail;
                    break;
                }
            }
            customers[i].sprite = customer;
        }
    }

    private void SetCount(TextMeshProUGUI text, int count)
    {
        text.text = count + "ÀÜ";
    }

    private void SetAchievement(int _perfect, int _fail)
    {
        int total = _perfect + _fail;
        float achievement = 0f;
        string str_achievement = "0";

        if (total != 0)
        {
            if (_perfect == 0)
            {
                str_achievement = "0";
            }
            else
            {
                achievement = (float)_perfect / total * 100;
                str_achievement = achievement.ToString("#.#");
            }            
        }

        Debug.Log($"achievement: {achievement}, str_achievement: {str_achievement}");

        //achievementRate.text = ": " + achievement.ToString() + "%";
        achievementRate.text = ": " + str_achievement + "%";
    }

    public void OpenReport()
    {
        SetReport();

        reportBackground.SetActive(true);
        reportPanel.SetActive(true);
    }

    public void Confirm()
    {
        GameManager.instance.DayEnd();
    }
}
