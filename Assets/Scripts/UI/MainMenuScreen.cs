using ArmyClash.Core.Services.SceneLoader;
using ArmyClash.Game.Services.RandomSeed;
using TMPro;
using UniRx;
using UnityEngine;
using UnityEngine.UI;
using Zenject;

namespace ArmyClash.UI
{
  public class MainMenuScreen : MonoBehaviour
  {
    private ISceneLoaderService _sceneLoaderService;
    private IRandomSeedService _randomSeedService;
    
    [SerializeField] private Button _startBattleButton;
    [SerializeField] private InputField _seedInputField;
    [SerializeField] private TextMeshProUGUI _currentSeedText;

    private CompositeDisposable _disposables = new CompositeDisposable();

    [Inject]
    private void Construct(ISceneLoaderService sceneLoaderService, IRandomSeedService randomSeedService)
    {
      _sceneLoaderService = sceneLoaderService;
      _randomSeedService = randomSeedService;
    }

    private void Start()
    {
      SetCurrentSeedText();
      
      _startBattleButton.OnClickAsObservable()
        .Subscribe(_ => _sceneLoaderService.Load(Constants.GAME_SCENE_NAME))
        .AddTo(_disposables);
      
      _seedInputField.OnValueChangedAsObservable()
        .Subscribe(value =>
        {
          if (int.TryParse(value, out int seed))
          {
            _randomSeedService.SetRandomSeed(seed);
            SetCurrentSeedText();
          }
        })
        .AddTo(_disposables);
    }

    private void SetCurrentSeedText() => _currentSeedText.text = _randomSeedService.RandomSeed.ToString();

    private void OnDestroy()
    {
      _disposables.Clear();
    }
  }
}