using System;
using ArmyClash.Core.Services.CurtainProvider;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ArmyClash.Core.Services.SceneLoader
{
  public class SceneLoaderService : ISceneLoaderService
  {
    private readonly ILoadingCurtainProvider _loadingCurtainProvider;

    public string ActiveSceneName => SceneManager.GetActiveScene().name;

    public SceneLoaderService(ILoadingCurtainProvider loadingCurtainProvider)
    {
      _loadingCurtainProvider = loadingCurtainProvider;
    }

    public async UniTask Load(string name, float delayBeforeLoad = 0f, Action callback = null)
    {
      await UniTask.Delay(TimeSpan.FromSeconds(delayBeforeLoad));
      _loadingCurtainProvider.Show(action: () => LoadSceneAsync(name, callback).Forget());
    }

    private async UniTaskVoid LoadSceneAsync(string nextScene, Action callback = null)
    {
      AsyncOperation waitNextScene = SceneManager.LoadSceneAsync(nextScene);

      await UniTask.WaitUntil(() => waitNextScene.isDone);

      _loadingCurtainProvider.Hide();
      callback?.Invoke();
    }
  }
}