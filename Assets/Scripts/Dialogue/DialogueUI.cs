using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class DialogueUI : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private DialogueManager dialogueManager;

    [Header("Dialogue Bubble")]
    [SerializeField] private GameObject downBubble;
    [SerializeField] private GameObject centerBubble;
    [SerializeField] private GameObject rightBubble;

    [SerializeField] private Text downNameText;
    [SerializeField] private Text downDialogueText;

    [SerializeField] private Text centerNameText;
    [SerializeField] private Text centerDialogueText;    
 
    [SerializeField] private Text rightNameText;
    [SerializeField] private Text rightDialogueText;

    //private GameObject continueIcon;

    [Header("Select UI")]
    [SerializeField] private GameObject selectButtons;

    [SerializeField] private GameObject selectButton1;
    [SerializeField] private GameObject selectButton2;

    [SerializeField] private Text selectText1;
    [SerializeField] private Text selectText2;

    [Header("Select Button Sprites")]
    [SerializeField] private Sprite buttonDefault;
    [SerializeField] private Sprite buttonHighlighted;

    [Header("Portrait UI")]
    [SerializeField] private Image leftPortrait;
    [SerializeField] private Image centerPortrait;
    [SerializeField] private Image rightPortrait;

    private float leftX = -680;
    private float centerX = -68;
    private float rightX = 580;

    [Header("Dialogue State")]
    private int lineCount = 0; //대화 row 카운트
    private int contentCount = 0; //대사 카운트

    public int LineCount => lineCount;
    public int ContentCount => contentCount;

    [HideInInspector] public bool ignoreInputFrame = false;
    [HideInInspector] public bool isTyping = false;
    [HideInInspector] public bool skipContentTyping = false;

    [Header("Select State")]
    private int currentSelectButtonIndex = -1;
    private Select currentSelect;

    private void Awake()
    {
        selectButton1.GetComponent<Button>().onClick.AddListener(() => SelectButtonClick(0));
        selectButton2.GetComponent<Button>().onClick.AddListener(() => SelectButtonClick(1));
    }

    private void Start()
    {
        EndSelect();
    }

    private void Update()
    {
        if (dialogueManager.isSelect)
        {
            SelectButtonInputHandler();
        }

        /*
        if (dialogueManager.isNext)
        {
            dialogueNext.SetActive(true);
        }
        else
        {
            dialogueNext.SetActive(false);
        }
        */
    }

    #region Set
    public void SetLine(int value)
    {
        lineCount = value;
    }

    public void SetContent(int value)
    {
        contentCount = value;
    }
    #endregion

    #region Clear
    public void ClearNameText()
    {
        downNameText.text = "";
        centerNameText.text = "";
        rightNameText.text = "";
    }

    public void ClearDialogueText()
    {
        downDialogueText.text = "";
        centerDialogueText.text = "";
        rightDialogueText.text = "";
    }
    #endregion

    public void HideBubbles()
    {
        downBubble.SetActive(false);
        centerBubble.SetActive(false);
        rightBubble.SetActive(false);
    }

    #region Dialogue
    public void ShowDialogue(Dialogue[] _dialogues, int startLine = 0)
    {
        dialogueManager.dialogues = _dialogues;

        ClearNameText();
        ClearDialogueText();

        lineCount = startLine;
        contentCount = 0;

        // Event 시작 시 Customer 3명을 배치
        SetCustomers();

        DialogueWriter();
    }

    public void DialogueWriter()
    {
        Dialogue currentDialogue = dialogueManager.dialogues[lineCount];
        //bool isNamed = !string.IsNullOrEmpty(dialogueManager.dialogues[lineCount].name);
        bool isBoss = currentDialogue.name == "사장";

        //downBubble.SetActive(isBoss);
        //centerBubble.SetActive(!isBoss);
        //rightBubble.SetActive(!isBoss);
        HideBubbles();

        Text currentNameText;
        Text currentDialogueText;

        if (isBoss)
        {
            downBubble.SetActive(true);
            currentNameText = downNameText;
            currentDialogueText = downDialogueText;
        }
        else
        {
            //currentNameText = rightNameText;
            //currentDialogueText = rightDialogueText;

            // 대화하는 Customer의 자리 확인
            CustomerData customer = FindCustomer(currentDialogue.name, out int customerIndex);

            if (customer == null)
            {
                return;
            }

            // Customer 자리별 대화창 선택
            switch (customerIndex)
            {
                case 0: // Left →일단 없으니까 Center로
                    centerBubble.SetActive(true);
                    currentNameText = centerNameText;
                    currentDialogueText = centerDialogueText;
                    break;

                case 1: // Center
                    centerBubble.SetActive(true);
                    currentNameText = centerNameText;
                    currentDialogueText = centerDialogueText;
                    break;

                case 2: // Right
                    rightBubble.SetActive(true);
                    currentNameText = rightNameText;
                    currentDialogueText = rightDialogueText;
                    break;

                default:
                    rightBubble.SetActive(true);
                    currentNameText = rightNameText;
                    currentDialogueText = rightDialogueText;
                    return;
            }
        }

        currentNameText.text = currentDialogue.name;

        //Expression
        int expressionIndex = 0;

        if (currentDialogue.expression != null &&
            contentCount < currentDialogue.expression.Length)
        {
            expressionIndex =
                currentDialogue.expression[contentCount];
        }

        if (!isBoss)
        {
            SetExpression(
                currentDialogue.name,
                expressionIndex
            );
        }

        //replaceText
        string replaceText = ReplaceText(currentDialogue.content[contentCount]);

        //replaceText = replaceText.Replace("#", ","); //# → ,
        //replaceText = replaceText.Replace("@", "\n"); //@ → \n      

        StartCoroutine(TextTyping(currentDialogueText, replaceText, true));
    }

    public void EndDialogue()
    {
        lineCount = 0;
        contentCount = 0;

        HidePortraits();
        HideBubbles();
    }
    #endregion

    #region Select
    public IEnumerator ShowSelect(Select select)
    {
        if (select == null)
        {
            Debug.LogError("ShowSelect received NULL Select.");
            yield break;
        }

        if (select.content == null || select.content.Length < 2)
        {
            Debug.LogError("Select must have exactly 2 choices.");
            yield break;
        }

        HideBubbles();

        currentSelect = select;
        currentSelectButtonIndex = -1;

        // 선택지 UI 초기화
        selectText1.text = "";
        selectText2.text = "";

        // 대화 UI와 선택지 UI가 겹치지 않도록 처리
        ClearDialogueText();
        //dialogueText.text = "";

        // 선택지 버튼 표시
        selectButtons.SetActive(true);
        selectButton1.SetActive(true);
        selectButton2.SetActive(true);

        // 선택지 내용 출력
        string text1 = ReplaceText(currentSelect.content[0]);
        string text2 = ReplaceText(currentSelect.content[1]);

        yield return StartCoroutine(TextTyping(selectText1, text1, false));
        yield return StartCoroutine(TextTyping(selectText2, text2, false));
        //selectText1.text = text1;
        //selectText2.text = text2;

        //HighlightSelectButton();
    }
    public void SelectButtonClick(int index)
    {
        if (isTyping || ignoreInputFrame)
        {
            return;
        }

        currentSelectButtonIndex = index;

        HighlightSelectButton();

        SelectButtonSelected();
    }

    private void SelectButtonInputHandler()
    {
        // 좌측 → 1번 선택지
        if (Input.GetKeyDown(KeyCode.LeftArrow) ||
            Input.GetKeyDown(KeyCode.A))
        {
            currentSelectButtonIndex = 0;

            HighlightSelectButton();
            return;
        }

        // 우측 → 2번 선택지
        if (Input.GetKeyDown(KeyCode.RightArrow) ||
                 Input.GetKeyDown(KeyCode.D))
        {
            currentSelectButtonIndex = 1;

            HighlightSelectButton();
            return;
        }

        // 선택
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (currentSelectButtonIndex == -1)
            {
                return;
            }

            SelectButtonSelected();
        }
    }

    private void SelectButtonSelected()
    {
        if (currentSelect == null || currentSelectButtonIndex < 0 ||
            currentSelect.dialogue == null || currentSelect.dialogue.Length < 2)
        {
            return;
        }

        int selectedDialogue = currentSelect.dialogue[currentSelectButtonIndex];

        Debug.Log(
            $"Select : {currentSelectButtonIndex}, " +
            $"Dialogue : {selectedDialogue}"
        );

        EndSelect();

        dialogueManager.SelectDialogue(selectedDialogue);
    }

    private void HighlightSelectButton()
    {
        if (selectButton1 != null)
        {
            Image image1 = selectButton1.GetComponent<Image>();

            if (image1 != null)
            {
                image1.sprite = currentSelectButtonIndex == 0 ? buttonHighlighted : buttonDefault;
            }
        }

        if (selectButton2 != null)
        {
            Image image2 = selectButton2.GetComponent<Image>();

            if (image2 != null)
            {
                image2.sprite = currentSelectButtonIndex == 1 ? buttonHighlighted : buttonDefault;
            }
        }
    }

    public void EndSelect()
    {
        currentSelect = null;
        currentSelectButtonIndex = -1;

        if (selectButtons != null)
        {
            selectButtons.SetActive(false);
        }

        if (selectButton1 != null)
        {
            selectButton1.SetActive(false);
        }

        if (selectButton2 != null)
        {
            selectButton2.SetActive(false);
        }

        if (selectText1 != null)
        {
            selectText1.text = "";
        }

        if (selectText2 != null)
        {
            selectText2.text = "";
        }
    }
    #endregion

    #region Portrait
    private void SetCustomers()
    {
        EventData eventData = dialogueManager.CurrentEventData;

        if (eventData == null)
        {
            Debug.LogError("Current EventData is NULL");
            return;
        }

        if (eventData.Customers == null)
        {
            Debug.LogError("EventData.Customers is NULL");
            return;
        }

        // 우선 모든 Portrait 초기화
        HidePortraits();

        int customerCount = Mathf.Min(eventData.Customers.Length, 3);

        for (int i = 0; i < eventData.Customers.Length; i++)
        {
            CustomerData customer = eventData.Customers[i];

            if (customer == null)
            {
                continue;
            }

            Image targetImage = GetPortraitImage(i);

            if (targetImage == null)
            {
                continue;
            }

            Sprite portrait = customer.GetSprite(0);

            if (portrait == null)
            {
                Debug.LogError(
                    $"Default portrait not found. " +
                    $"Customer = {customer.CustomerName}, " +
                    $"Expression = 0"
                );

                continue;
            }

            targetImage.sprite = portrait;
            ApplyPortraitSetting(customer, targetImage, i);
            targetImage.gameObject.SetActive(true);
        }
    }

    public void ApplyPortraitSetting(CustomerData customer, Image targetImage, int customerIndex)
    {
        if (customer == null || targetImage == null)
        {
            return;
        }

        RectTransform rectTransform = targetImage.rectTransform;
        PortraitSetting setting = customer.portraitSetting;

        float positionX;

        switch (customerIndex)
        {
            case 0:
                positionX = leftX;
                break;

            case 1:
                positionX = centerX;
                break;

            case 2:
                positionX = rightX;
                break;

            default:
                positionX = rightX;
                break;
        }

        rectTransform.anchoredPosition = new Vector2(positionX, setting.positionY);
        rectTransform.sizeDelta = customer.portraitSetting.size;
    }

    private Image GetPortraitImage(int customerIndex)
    {
        switch (customerIndex)
        {
            case 0:
                return leftPortrait;

            case 1:
                return centerPortrait;

            case 2:
                return rightPortrait;

            default:
                Debug.LogError(
                    $"Unsupported Customer index : {customerIndex}"
                );
                return null;
        }
    }

    private CustomerData FindCustomer(string customerName, out int customerIndex)
    {
        customerIndex = -1;

        EventData eventData = dialogueManager.CurrentEventData;

        if (eventData == null)
        {
            Debug.LogError("Current EventData is NULL");
            return null;
        }
        if (eventData.Customers == null)
        {
            Debug.LogError("EventData.Customers is NULL");
        }
        
        for (int i = 0; i < eventData.Customers.Length; i++)
        {
            CustomerData customer = eventData.Customers[i];

            if (customer == null)
            {
                continue;
            }

            if (customer.CustomerName == customerName)
            {
                customerIndex = i;
                return customer;
            }
        }

        Debug.LogError($"Customer not found: {customerName}");

        return null;
    }

    private void SetExpression(string customerName, int expression)
    {
        CustomerData customer = FindCustomer(customerName, out int customerIndex);

        if (customer == null)
        {
            return;
        }

        Sprite portrait = customer.GetSprite(expression);

        if (portrait == null)
        {
            Debug.LogError($"Portrait not found.\nCustomer = {customer.CustomerName}\nExpression = {expression}");

            return;
        }

        Image targetImage = GetPortraitImage(customerIndex);

        if (targetImage == null)
        {
            return;
        }

        targetImage.sprite = portrait;
    }


    private void HidePortraits()
    {
        if (leftPortrait != null)
        {
            leftPortrait.gameObject.SetActive(false);
            leftPortrait.sprite = null;
        }

        if (centerPortrait != null)
        {
            centerPortrait.gameObject.SetActive(false);
            centerPortrait.sprite = null;
        }

        if (rightPortrait != null)
        {
            rightPortrait.gameObject.SetActive(false);
            rightPortrait.sprite = null;
        }
    }

    #endregion

    #region Text
    private string ReplaceText(string _text)
    {
        string replaceText = _text;

        replaceText = replaceText.Replace("#", ","); //# → ,
        replaceText = replaceText.Replace("@", "\n"); //@ → \n

        return replaceText;
    }

    private IEnumerator TextTyping(Text currentText, string _text, bool isContent)
    {
        isTyping = true;

        ignoreInputFrame = true;
        yield return null; //1프레임 대기
        ignoreInputFrame = false;

        if (isContent)
        {
            dialogueManager.isNext = false;
        }

        currentText.text = "";

        for (int i = 0; i < _text.Length; i++)
        {
            if (skipContentTyping)
            {
                currentText.text = _text;
                break;
            }

            currentText.text += _text[i];
            Audiomanager.instance.PlaySubSFXName("Talk");

            yield return new WaitForSeconds(0.03f);
        }

        if (isContent)
        {
            dialogueManager.LogManager.AddLog(dialogueManager.dialogues[lineCount].name, _text);

            dialogueManager.isNext = true;
        }

        isTyping = false;
        skipContentTyping = false;
    }
    #endregion
}
