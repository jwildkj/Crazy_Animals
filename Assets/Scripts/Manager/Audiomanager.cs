using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Audiomanager : MonoBehaviour
{
    public static Audiomanager instance;
    public bool Debug;
    private AudioSource BGMsource;
    private AudioSource SFXsource;
    private AudioSource SubSFXsource;
    // Start is called before the first frame update

    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
        }
        else
        {
            Destroy(gameObject);
        }
    }
    private void Start()
    {
        BGMsource = transform.GetChild(0).GetComponent<AudioSource>();
        SFXsource = transform.GetChild(1).GetComponent<AudioSource>();        
        SubSFXsource = transform.GetChild(2).GetComponent<AudioSource>();        
        Delegate.OnTitleLoaded += ()=> {
            BGMsource.clip = Resourcemanager.instance.BGM[1];
            BGMsource.Play();
        };
        if (Debug) TitleBGM();
        Func.DelayAction(this, 0.1f, () => { SFXsource.Play(); });
    }
    public void PlayBGMString(string _idx)
    {
        int result = 0;
        int.TryParse(_idx, out result);
        if(BGMsource.clip.name == Resourcemanager.instance.BGM[result].name) return;
        BGMsource.clip = Resourcemanager.instance.BGM[result];
        BGMsource.Play();
    }

    public void PlayBGM(int _idx)
    {
        if (BGMsource.clip.name == Resourcemanager.instance.BGM[_idx].name) return;
        BGMsource.clip = Resourcemanager.instance.BGM[_idx];
        BGMsource.Play();
    }

    public void StopBGM()
    {
        BGMsource.Stop();
    }
    public void PlaySFX(int _idx)
    {
        SFXsource.clip = Resourcemanager.instance.SFX[_idx];
        SFXsource.Play();
    }

    public void PlaySFXString(string _idx)
    {
        int result = 0;
        int.TryParse(_idx, out result);
        SFXsource.clip = Resourcemanager.instance.SFX[result];
        SFXsource.Play();
    }
    public void PlaySFXName(string _name)
    {
        SFXsource.clip = Resourcemanager.instance.GetSFX(_name);
        SFXsource.Play();
    }
    public void PlaySubSFXName(string _name)
    {
        SubSFXsource.clip = Resourcemanager.instance.GetSFX(_name);
        SubSFXsource.Play();
    }

    public void StopSFX()
    {
        SFXsource.Stop();
        SubSFXsource.Stop();
    }

    private void TitleBGM()
    {
        BGMsource.clip = Resourcemanager.instance.BGM[1];
        BGMsource.Play();
    }

    public void SetLoop(int _bgmorvfx, bool _loop)
    {
        if (_bgmorvfx == 0)
        {
            BGMsource.loop = _loop;
        }
        else
        {
            SFXsource.loop = _loop;
            SubSFXsource.loop = _loop;
        }
    }
}
