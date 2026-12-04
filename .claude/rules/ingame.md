---
paths:
  - "Assets/01_Script/Ingame/**/*.cs"
  - "Assets/01_Script/UI/**/*.cs"
---

# 인게임 구조

- 연출 종류: `ScaleFeedback`, `FlashFeedback`, `CameraShakeFeedback`, `SoundFeedback`, `DamageFloaterFeedback`, `ClickEffectFeedback`. 모두 `IFeedback`을 구현하며 `Capybara` 아래에 붙는다.
- 새 연출은 `IFeedback`을 구현해 `Capybara` 자식에 붙이면 된다. `Capybara`와 `FeedbackContainer`는 고치지 않는다. 추가 절차는 `add-feedback` 스킬을 따른다.
- `ClickEffectFeedback`은 `ClickType.Manual`일 때만 재생한다. 연출이 클릭 종류별로 달라야 하면 `ClickInfo.ClickType`으로 가른다.
- `DamageFloaterFeedback`과 `ClickEffectFeedback`은 Lean Pool(`LeanPool.Spawn`/`Despawn`)로 프리팹을 재사용한다.
- 클릭과 자동 공격은 `Capybara`만 안다. `Capybara`가 `Clicker`나 `AutoClicker`를 참조하지 않는다.
- 재화는 `CurrencyManager`로만 바꾼다. 화면은 `CurrencyManager`의 이벤트를 구독해 바뀔 때만 다시 그리고, `Update`에서 값을 읽지 않는다.
