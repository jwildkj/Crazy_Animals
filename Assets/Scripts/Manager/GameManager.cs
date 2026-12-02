
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using static Func;
[System.Serializable]
public class OrderData
{
    public RecipeData RecipeData;
    public bool Succeded;
    public int Price;
}
[System.Serializable]
public class EventDataa
{
    public EventData[] Events;
}

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    public DialogueManager dialogueManager;

    [Space(20)]
    public EventDataa[] Days;

    [Space(100)]
    [Header("Internal")]
    [SerializeField] private int Curevent = 0;
    public int CurdrinkCount = 0;
    public List<RecipeData> CurDrinks;
    public List<OrderData> OrderData = new List<OrderData>();

    private DialogueType currentDialogueType;
    public enum DialogueType
    {
        INTRO,
        RESULT
    }

    public bool ReturningFromTeaGame;

    public string LastOrderLine;

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            Delegate.OnMainGameLoaded += Init;
            //Delegate.OnNextDialogueRequeated += Next;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Delegate.OnMainGameLoaded -= Init;
            //Delegate.OnNextDialogueRequeated -= Next;
            Destroy(gameObject);
        }

    }

    private void Init()
    {
        Debug.Log("INIT");

        //Animationmanager.instance.animations[0] = DialogueAnimation;
        //Customer = UImanager.instance.UIs[1].GetComponent<Image>();
        dialogueManager = FindObjectOfType<DialogueManager>();
        if (dialogueManager == null)
        {
            Debug.Log("GameManager DialogueManager is NULL");
        }
        dialogueManager.OnDialogueFinished -= HandleDialogueFinished; //중복되지 않게 한 번 빼고 더하기
        dialogueManager.OnDialogueFinished += HandleDialogueFinished;
        //Name = UImanager.instance.UIs[2].GetComponent<TextMeshProUGUI>();
        //Dialogue = UImanager.instance.UIs[3].GetComponent<TextMeshProUGUI>();
        if (ReturningFromTeaGame)
        {
            ReturningFromTeaGame = false;
            return;
        }
        OrderData.Clear();
        StartDay();
        //if ( State.NORMAL == Curstate) StartDay();
        //else StartDialogue();
    }
    private void StartDialogue(string dialogueCSV, int startLine = 0, string selectCSV = null) //이거 왜 분리했어? SetIntro에서 걍 해도 될 것 같은디
    {
        EventData currentEvent = Days[DataManager.instance.Day].Events[Curevent];

        dialogueManager.StartDialogue(currentEvent, dialogueCSV, startLine, selectCSV);
    }

    private void SetCSV() //csv 배열 중 어느 대화를 진행할 지 랜덤으로 지정
    {
        EventData eventData = Days[DataManager.instance.Day].Events[Curevent];
        //추후 일차에 따라 대화 내용(주문하는 차) 조건이 들어가야 하면 수정

        //초기화
        eventData.introCSV = "";
        eventData.introSelectCSV = "";
        eventData.resultCSV = "";
        eventData.resultSelectCSV = "";

        if (!(eventData.introList.Length == eventData.introSelectList.Length
            && eventData.introList.Length == eventData.resultList.Length
            && eventData.introList.Length == eventData.resultSelectList.Length))
        {
            Debug.LogWarning("introList, introSelectList, resultList, resultSelectList의 길이가 다릅니다.");
            return;
        }

        // 랜덤 선택
        int i = UnityEngine.Random.Range(0, eventData.introList.Length);

        // CSV 할당
        eventData.introCSV = eventData.introList[i];
        eventData.introSelectCSV = eventData.introSelectList[i];
        eventData.resultCSV = eventData.resultList[i];
        eventData.resultSelectCSV = eventData.resultSelectList[i];

        Debug.Log($"introCSV = {eventData.introCSV}\nintroSelectCSV = {eventData.introSelectCSV}" +
            $"resultCSV = {eventData.resultCSV}\nresultSelectCSV = {eventData.resultSelectCSV}");
    }
    private void StartDay()
    {
        Debug.Log("START DAY");

        Invoke("StartIntro", 2);
    }
    private void StartIntro()
    {
        Debug.Log("INTRO START");
        //Curdialogue = 0;
        CurdrinkCount = Days[DataManager.instance.Day].Events[Curevent].OrderedDrinks.Count;
        CurDrinks = Days[DataManager.instance.Day].Events[Curevent].OrderedDrinks;

        //UpdateDialogue();

        //PortraitManager.instance.SetCustomer(Days[Day].Events[Curevent].GetCustomer(POS.MIDDLE));

        //isResultDialogue = false;
        currentDialogueType = DialogueType.INTRO;

        SetCSV();
        StartDialogue($"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].introCSV}", 0, $"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].introSelectCSV}");
    }

    public IEnumerator Judge(List<RecipeData> recipeData)
    {
        //if (null == Customer) return;
        //if (null == Days[Day].Events[Curevent].GetCustomer(POS.MIDDLE)){
        //    Customer.enabled = false;
        Debug.Log("GameManager Judge");
        Debug.Log($"{SceneManager.GetActiveScene().name}");

        yield return new WaitForSeconds(0.1f);

        //isResultDialogue = true;
        currentDialogueType = DialogueType.RESULT;
        Debug.Log("DialogueType => RESULT");

        List<RecipeData> OrderedDrinks = Days[DataManager.instance.Day].Events[Curevent].OrderedDrinks;

        foreach (var item in OrderedDrinks)
        {
            OrderData orderData = new OrderData();
            int idx = recipeData.IndexOf(item);
            orderData.RecipeData = item;
            orderData.Price = item.price;
            if (idx != -1)
            {
                orderData.Succeded = true;
                Debug.Log("GameManager Judge 성공");

                StartDialogue($"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].resultCSV}", 0, $"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].resultSelectCSV}");

            }
            else
            {
                orderData.Succeded = false;
                Debug.Log("GameManager Judge 실패");

                StartDialogue($"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].resultCSV}", 1, $"Dialogues/{Days[DataManager.instance.Day].Events[Curevent].resultSelectCSV}");
            }
            OrderData.Add(orderData);
        }
    }

    private void HandleDialogueFinished()
    {
        Debug.Log($"HandleDialogueFinished / type = {currentDialogueType}");

        //if (Curstate == State.NORMAL && 0 == Curdialogue)
        //{
        //    Animationmanager.instance.PlayAnim(1, "CustomerUp");
        //    Animationmanager.instance.PlayAnim(0, "DialogueUp");
        //}
        //else
        //{
        //    Animationmanager.instance.PlayAnim(1, "CustomerInstUp", true);
        //    Animationmanager.instance.PlayAnim(0, "DialogueInstUp", true);

        switch (currentDialogueType)
        {
            case DialogueType.INTRO:
                OnIntroFinished();
                break;

            case DialogueType.RESULT:
                OnResultFinished();
                break;
        }
    }
    private void OnIntroFinished()
    {
        Debug.Log("OnIntroFinished 실행");
        
        string resultCSV = Days[DataManager.instance.Day].Events[Curevent].resultCSV;

        if (string.IsNullOrWhiteSpace(resultCSV))
        {
            AdvanceEvent();
        }
        else
        {
            Scenemanager.instance.FadeOutAndChangeScene("TeaGame");
        }
    }

    private void OnResultFinished()
    {
        AdvanceEvent();
    }

    private void AdvanceEvent()
    {
        //Curstate = State.NORMAL;
        //Curdialogue = 0;
        //dialogueManager.OnDialogueFinished -= EndDialogue;

        ++Curevent;
        ReturningFromTeaGame = false;

        //Animationmanager.instance.PlayAnim(0, "DialogueDown");
        //Animationmanager.instance.PlayAnim(1, "CustomerDown");

        if (IsDayFinished())
        {
            //Invoke("DayEnd", 1);
            ReportManager reportManager = FindObjectOfType<ReportManager>();
            reportManager.OpenReport();
        }
        else
        {
            Invoke("StartIntro", 1);
        }
    }

    private bool IsDayFinished()
    {
        return Curevent >= Days[DataManager.instance.Day].Events.Length;
    }

    public void DayEnd()
    {
        ++DataManager.instance.Day;
        Curevent = 0;
        if(DataManager.instance.Day > 4) Scenemanager.instance.FadeOutAndChangeScene("Ending");
        else Scenemanager.instance.FadeOutAndChangeScene("Farm");
    }
}
