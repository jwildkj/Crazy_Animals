using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class LastManager : MonoBehaviour
{
    [Header("Reference")]
    //public GameManager gameManager;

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
        SetLastOrder();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.L))
        {
            OpenLast();
        }
        else if (isLastOpened && Input.GetMouseButtonDown(0))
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

    public void SetLastOrder()
    {
        GameManager gameManager = FindObjectOfType<GameManager>();
        //replaceText
        string replaceText = gameManager.LastOrderLine;

        replaceText = replaceText.Replace("#", ","); //# → ,
        replaceText = replaceText.Replace("@", "\n"); //@ → \n    

        lastText.text = replaceText;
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
