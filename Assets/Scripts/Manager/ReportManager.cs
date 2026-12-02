using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class ReportManager : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private GameObject reportBackground;
    [SerializeField] private GameObject reportPanel;
    [SerializeField] private GameObject customerImage0;
    [SerializeField] private GameObject customerImage1;
    [SerializeField] private GameObject customerImage2;
    [SerializeField] private TextMeshProUGUI prefectCount;
    [SerializeField] private TextMeshProUGUI failCount;
    [SerializeField] private TextMeshProUGUI trashCount;
    [SerializeField] private TextMeshProUGUI achievementRate;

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

        SetCount(prefectCount, perfect);
        SetCount(failCount, fail);
        SetCount(trashCount, trash);
        //float successRate = (float)perfect / (perfect + fail) * 100;
        //successRate = Math.round(successRate * 10) / 10.0f;

        float achievement = (float)perfect / (perfect + fail) * 100;
        string str_achievement = achievement.ToString("#.#");
        Debug.Log($"acivement: {achievement}, str_achievement: {str_achievement}");
        achievementRate.text = ": " + str_achievement + "%";
    }

    private void SetCount(TextMeshProUGUI text, int count)
    {
        text.text = count + "¿‹";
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
