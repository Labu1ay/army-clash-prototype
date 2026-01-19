using System;
using Cysharp.Threading.Tasks;

namespace ArmyClash.Core.Services.SceneLoader
{
  public interface ISceneLoaderService {
    string ActiveSceneName { get; }
    UniTask Load(string name, float delayBeforeLoad = 0f, Action callback = null);
  }
}