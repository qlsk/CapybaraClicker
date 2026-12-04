---
paths:
  - "Assets/01.Scripts/InGame/**/*.cs"
---

# 인게임 구조

- 연출 종류: `ScaleFeedback`, `FlashFeedback`, `CameraShakeFeedback`, `SoundFeedback`, `DamageFloaterFeedback`, `ClickEffectFeedback`. 모두 `IFeedback`을 구현하며 `Capybara` 아래에 붙는다.
- 새 연출은 `IFeedback`을 구현해 `Capybara` 자식에 붙이면 된다. `Capybara`와 `FeedbackContainer`는 고치지 않는다. 추가 절차는 `add-feedback` 스킬을 따른다.
- `ClickEffectFeedback`과 `CameraShakeFeedback`은 `ClickType.Manual`일 때만 재생한다. 연출이 클릭 종류별로 달라야 하면 `ClickInfo.ClickType`으로 가른다.
- `DamageFloaterFeedback`과 `ClickEffectFeedback`은 Lean Pool(`LeanPool.Spawn`/`Despawn`)로 프리팹을 재사용한다.
- 클릭과 자동 공격은 `Capybara`만 안다. `Capybara`가 `Clicker`나 `AutoClicker`를 참조하지 않는다.
- `Clicker`와 `AutoClicker`는 대미지를 `UpgradeManager`의 `ClickPower`와 `AutoPower`에서 읽는다. 아웃게임 매니저를 쓰는 규칙은 `outgame.md`를 따른다.
