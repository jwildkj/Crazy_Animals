using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LastManager : MonoBehaviour
{
    [Header("UI")]
    public GameObject backdrop;
    public GameObject lastPanel;
    public TextMeshProUGUI lastText;

    public bool isLastOpened;


    private void Awake()
    {
        backdrop.SetActive(false);
        lastPanel.SetActive(false);
    }

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (isLastOpened && Input.GetMouseButtonDown(0))
        {
            // 마우스 클릭 위치가 UI 위에 있는지 확인
            if (!RectTransformUtility.RectangleContainsScreenPoint(
                lastPanel.GetComponent<RectTransform>(),
                Input.mousePosition,
                null))
            {
                CloseLast();
            }
        }
    }

    public void OpenLast()
    {
        isLastOpened = true;
        lastPanel.SetActive(true);
        backdrop.SetActive(true);
    }

    public void CloseLast()
    {
        backdrop.SetActive(false);
        lastPanel.SetActive(false);
        isLastOpened = false;
    }
}
