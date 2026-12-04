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
    [SerializeField] private TextMeshProUGUI dayText;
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
        SetDay();

        SetPortrait();

        int perfect = GameManager.instance.Success;
        int fail = GameManager.instance.Fail;
        int trash = GameManager.instance.Trash;

        SetCount(prefectCount, perfect);
        SetCount(failCount, fail);
        SetCount(trashCount, trash);

        SetAchievement(perfect, fail);
        //float achievement = (float)perfect / (perfect + fail) * 100;
        //string str_achievement = achievement.ToString("#.#");
        //achievementRate.text = ": " + str_achievement + "%";
    }

    private void SetDay()
    {
        int day = DataManager.instance.Day + 1;
        dayText.text = day + "일째";
    }

    private void SetPortrait()
    {
        EventData[] eventData = GameManager.instance.Days[DataManager.instance.Day].Events;
        int slotIndex = 0; // customers UI 슬롯용 인덱스 (0, 1, 2)
        //Sprite customer= null;
        //bool isMonologue = false;

        for (int i = 0; i < eventData.Length; ++i)
        {
            if (slotIndex >= customers.Count)
            {
                break; // customers 배열 범위 초과 방지
            }            

            CustomerData[] customerData = eventData[i].Customers;
            bool isMonologue = true;
            Sprite customer = null;

            if (customerData != null)
            {
                for (int j = 0; j < customerData.Length; j++)
                {
                    if (customerData[j] != null)
                    {
                        isMonologue = false;

                        if (customerData[j].name == "명인" || customerData[j].name == "명재")
                        {
                            customer = MyeongThumb;
                        }
                        else
                        {
                            customer = customerData[j].Subnail;
                        }
                        break;
                    }
                }
            }

            if (isMonologue)
            {
                continue;
            }

            customers[slotIndex].sprite = customer;
            slotIndex++;
        }
    }

    private void SetCount(TextMeshProUGUI text, int count)
    {
        text.text = count + "잔";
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
        Audiomanager.instance.PlaySFXName("ButtonSelect");
        GameManager.instance.DayEnd();
    }
}
