using System;
using Cysharp.Threading.Tasks;

namespace ArmyClash.Core.Services.CurtainProvider
{
  public interface ILoadingCurtainProvider
  {
    UniTaskVoid Show(float fadeDuration = 0.2f, Action action = null);
    void Hide(float duration = 0.2f, Action action = null);
  }
}