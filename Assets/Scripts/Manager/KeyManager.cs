using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
public class KeyManager : MonoBehaviour
{
    private static bool HasInstance = false;
    [Header("KeyCodes")]
    [SerializeField]private List<KeyCode> KeyCodes = new List<KeyCode>();
    GameObject PauseObj;
    GameObject BookObj;
    Volume VolumeObj;
    Dictionarymanager DicManager;
    private void Awake()
    {
        if (HasInstance)
        {
            Destroy(gameObject);
        }
        else
        {
            HasInstance = true;
            DontDestroyOnLoad(gameObject);
        }

    }
    private void Start()
    {
        PauseObj = UImanager.instance.UIs[7];
        VolumeObj = UImanager.instance.UIs[8].GetComponent<Volume>();
        BookObj = UImanager.instance.UIs[9];
        DicManager = UImanager.instance.UIs[10].GetComponent<Dictionarymanager>();
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCodes[0])) // pause
        {
            if (BookObj.activeSelf == true) return;
            Audiomanager.instance.PlaySFXName("ButtonSelect");
            if (Scenemanager.instance.CurrentScene == "Farm" ||
                Scenemanager.instance.CurrentScene == "MainGame" ||
                Scenemanager.instance.CurrentScene == "Teagame")
            {
                PauseObj.SetActive(!PauseObj.activeSelf);
                VolumeObj.enabled = PauseObj.activeSelf;
            }
        }
        if (Input.GetKeyDown(KeyCodes[1])) // dic
        {
            if (PauseObj.activeSelf == true) return;
            if (Scenemanager.instance.CurrentScene == "Farm" ||
                Scenemanager.instance.CurrentScene == "MainGame"||
                Scenemanager.instance.CurrentScene == "Teagame")
            {
                if (BookObj.activeSelf == false)
                {
                    Audiomanager.instance.PlaySFXName("Paper");
                    DicManager.TurntoPage(0);
                }
                else
                {
                    Audiomanager.instance.PlaySFXName("BookClose");

                }
                BookObj.SetActive(!BookObj.activeSelf);
            }
        }
    }
}
