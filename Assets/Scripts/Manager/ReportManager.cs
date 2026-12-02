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
    [SerializeField] private TextMeshProUGUI throwCount;
    [SerializeField] private TextMeshProUGUI achievementRate;

    private void Awake()
    {
        reportBackground.SetActive(false);
        reportPanel.SetActive(false);
    }

    private void SetReport()
    {

    }

    public void OpenReport()
    {
        //데이터넣는거함수쓰기

        reportBackground.SetActive(true);
        reportPanel.SetActive(true);
    }

    public void Confirm()
    {
        GameManager.instance.DayEnd();
    }
}
