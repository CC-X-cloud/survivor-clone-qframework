using QFramework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace WebProject
{
    public class DaethPanelData : UIPanelData { }

    public partial class DaethPanel : UIPanel
    {
        public Button BackBtn;

        protected override void OnInit(IUIData uiData = null)
        {
            mData = uiData as DaethPanelData ?? new DaethPanelData();
            BackBtn.onClick.AddListener(ReturnToMenu);
        }

        void ReturnToMenu()
        {
            // CORE-LOOP: close the tracked panel and release pause before returning.
            BackBtn.interactable = false;
            CloseSelf();
            Time.timeScale = 1f;
            SceneManager.LoadScene("StartScene");
        }

        protected override void OnClose() { }
    }
}
