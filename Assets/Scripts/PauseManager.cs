using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace DefaultNamespace
{
    public class PauseManager
    {
        [Inject]
        private Canvas pauseMenu;
        
        public void Pause()
        {
            Time.timeScale = 0f;
            pauseMenu.enabled = true;
        }

        public void UnPause()
        {
            Time.timeScale = 1f;
            pauseMenu.enabled = false;
        }
    }
}