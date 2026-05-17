using DefaultNamespace;
using UnityEngine;
using Zenject;

public class Pause : MonoBehaviour
{
    [Inject] PauseManager _pauseManager;
    [SerializeField] private Settings _settings;

    public void Start()
    {
        UnPauseGame();
    }
    
    public void PauseGame(){
        _settings.Clear();
        _pauseManager.Pause();
    }
    
    public void UnPauseGame(){
        _pauseManager.UnPause();
    }
}
