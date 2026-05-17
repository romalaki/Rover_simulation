using DefaultNamespace;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

public class GameInstaller : MonoInstaller
{
    [SerializeField] private GameObject    roverGameObject;
    [SerializeField] private RoverSettings roverSettings;
    [SerializeField] private Canvas pauseMenu;

    public override void InstallBindings()
    {
        Container.Bind<Rigidbody>()
            .FromComponentOn(roverGameObject)
            .AsSingle();

        Container.BindInstance(roverSettings).AsSingle();

        Container.Bind<RoverController>()
            .AsSingle();

        Container.Bind<PauseManager>().AsSingle();
        
        Container.BindInstance(pauseMenu).AsSingle();
    }
}