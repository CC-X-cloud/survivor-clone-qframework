using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using QFramework;
using WebProject;

public class StartPanel : ViewController
{
    [Header("UI Elements")]
    [SerializeField]
    private Button StartButton;
    [SerializeField]
    private Button SettingButton;
    [SerializeField]
    private Button EndButton;

    public void Start()
    {
        if (StartButton == null || SettingButton == null || EndButton == null)
        {
            Debug.LogError("One or more UI elements are not assigned in the inspector.");
            return;
        }
        StartButton.onClick.AddListener(OnStartClick);
        SettingButton.onClick.AddListener(OnSettingClick);
        EndButton.onClick.AddListener(OnEndClick);
    }

    public void OnStartClick()
    {
        UIKit.OpenPanel<PlayerSelect>();
    }
    public void OnSettingClick()
    {
        Debug.Log("Setting button clicked");
    }
    public void OnEndClick() {
        Application.Quit();
    }
}
