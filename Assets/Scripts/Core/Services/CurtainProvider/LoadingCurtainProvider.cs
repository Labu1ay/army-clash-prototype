using System;
using ArmyClash.Core.Services.AssetProvider;
using ArmyClash.UI;
using Cysharp.Threading.Tasks;
using Zenject;

namespace ArmyClash.Core.Services.CurtainProvider
{
  public class LoadingCurtainProvider : ILoadingCurtainProvider
  {
    private const string CURTAIN_PATH = "LoadingCurtain";
    
    private readonly IAssetService _assetService;
    private readonly DiContainer _diContainer;
    
    private LoadingCurtain _curtain;

    public LoadingCurtainProvider(IAssetService assetService, DiContainer diContainer)
    {
      _assetService = assetService;
      _diContainer = diContainer;
    }

    public async UniTaskVoid Show(float fadeDuration = 0.2f, Action action = null)
    {
      _curtain ??= await _assetService.Instantiate<LoadingCurtain>(CURTAIN_PATH, _diContainer);
      _curtain.Show(fadeDuration, action);
    }

    public void Hide(float duration = 0.2f, Action action = null)
    {
      _curtain?.Hide(duration, action);
    }
  }
}