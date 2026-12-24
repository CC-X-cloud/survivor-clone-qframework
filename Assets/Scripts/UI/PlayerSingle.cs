using QFramework;
using UnityEngine.SceneManagement;

namespace WebProject
{
    public partial class PlayerSingle : ViewController
    {
        PlayerSO player;

        public void Init(PlayerSO playerSO)
        {
            player = playerSO;
            PlayerImage.sprite = player.playerImage;
        }

        void Start()
        {
            SelectBtn.onClick.AddListener(SelectPlayer);
        }

        void SelectPlayer()
        {
            // CORE-LOOP: close the tracked panel before leaving the menu scene.
            this.SendCommand(new PlayerModelInitCommand(player));
            UnityEngine.Time.timeScale = 1f;
            UIKit.ClosePanel<PlayerSelect>();
            SceneManager.LoadScene("GamePlay");
        }
    }
}
