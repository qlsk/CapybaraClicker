---
name: add-feedback
description: IFeedback을 구현하는 새 피드백 컴포넌트를 추가할 때 쓴다. 예: 피드백 추가, 타격 시 화면 흔들기, 대미지 숫자 띄우기
---

# add-feedback

`IFeedback`을 구현하는 피드백 컴포넌트를 `Feedback` 폴더에 하나 추가한다.

## 먼저 읽을 것

- `CLAUDE.md` (코드 규칙, 한국어 주석, 작업 범위)
- `Assets/01.Scripts/InGame/Feedback/IFeedback.cs`, `FeedbackContainer.cs`
- 같은 폴더의 기존 피드백 (`ScaleFeedback`, `FlashFeedback`, `SoundFeedback` 등)

## 작업 순서

1. `PlayFeedback`의 매개변수(현재 `ClickInfo`: Damage, HitPosition, ClickType)와, 새 연출에 필요한 참조·조절값을 확인한다.
2. `Capybara`, `FeedbackContainer`, `IFeedback`, `GameManager`나 기존 피드백을 바꿔야 하면 **파일을 만들기 전에 멈추고** 이유를 알린다.
3. `Assets/01.Scripts/InGame/Feedback/<이름>Feedback.cs` 하나만 만든다. (폴더 이름은 실제 경로 기준이다. `01_Script` 같은 표기가 아니라 `01.Scripts/InGame`이다.)
4. 서식 검사를 돌린다.
   ```sh
   dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/
   ```
   Unity CLI(또는 Unity MCP)가 연결돼 있으면 다시 컴파일해 Console을 확인한다. 연결이 없으면 "컴파일 미확인"으로 보고한다.

## 구현 규칙

- `MonoBehaviour, IFeedback`을 구현한다. `PlayFeedback`은 `public`으로 적는다.
- `PlayFeedback`은 연출만 한다. 골드나 게임 데이터를 바꾸지 않는다. 다른 피드백, `Capybara`, `GameManager`를 참조하지 않는다.
- 조절값은 기본값을 둔 `[SerializeField] private _camelCase` 필드로 둔다. 고정된 참조는 `Awake`에서 한 번 찾는다.
- 같은 대상에 Tween을 다시 시작하면 이전 Tween을 끊고(`DOKill`) 기준값으로 되돌린 뒤 시작한다. (`ScaleFeedback`처럼 원래 값을 `Awake`에서 저장해 둔다.)
- 필수 Inspector 칸이 비어 있으면 조용히 건너뛰지 않는다. `Awake`에서 `Debug.LogError`로 알리거나 `[RequireComponent]`를 쓴다.
- 코드 규칙은 `CLAUDE.md`를 따른다: 접근 제한자 명시, Allman 중괄호, 한국어 주석(클래스 위 한 줄, 메서드 안은 단계마다 한 줄).
- 씬과 프리팹은 건드리지 않는다.

## 보고할 것

- 새 파일 경로, 기존 파일 변경 여부
- 서식 검사 결과, Console 확인 여부 (미확인이면 그렇게 적는다)
- 붙일 오브젝트, 연결할 Inspector 칸, Play에서 볼 동작
