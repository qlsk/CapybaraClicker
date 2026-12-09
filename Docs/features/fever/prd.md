# 피버 모드 PRD

- 기준 문서: [`spec-fixed.md`](spec-fixed.md) (규칙의 원본. 이 문서와 다르면 `spec-fixed.md`를 따른다. 단, 3장 기술 결정이 정의서를 바꾸는 곳은 3장을 따르고, 「정의서에 반영할 것」에 모아 둔다)
- 상태: 초안 (기술 결정 ADR-1~8 모두 결정. 구조 결정은 ADR-1. ADR-2, ADR-3, ADR-6, ADR-7의 남은 부분은 사람이 "추천대로" 정했다)

## 정의서와 다른 곳

이 PRD와 [`tasks.md`](tasks.md)가 `spec-fixed.md`와 다르게 정한 곳이다. 정의서를 고칠 때 이 목록을 따른다.

| 무엇 | 정의서 | 이 문서 | 이유 |
| --- | --- | --- | --- |
| 판정 순서 확인 | 「테스트 (EditMode)」에서 판정 순서를 빼고 기술 결정 TODO 3으로 미뤘다 | 판정 순서(배율 → `Hit` → `Charge`)는 **Play로 확인**한다 (ADR-3) | `Clicker`가 `FeverManager`·`UpgradeManager` 싱글톤을 직접 불러 EditMode 테스트로 순서를 확인할 수 없다 |
| 기획 값이 잘못됐을 때 | 「기획 값」, 「엣지 케이스」: 오류 로그를 남기고 동작은 TODO | 3장 ADR-6 | 「정의서에 반영할 것」 참고 |

## 1. 개요

### 목적

카피바라를 계속 누르는 손맛에 짧은 보상을 더한다. 직접 50번 누르면 7초 동안 대미지가 두 배가 되어, 연타할 이유와 골드를 크게 버는 순간을 만든다.

### 핵심 규칙 요약

| 항목 | 내용 | 기준 |
| --- | --- | --- |
| 충전 | 카피바라를 직접 맞힐 때마다 1. 자동 공격은 충전하지 않는다 | 피버 규칙 1 |
| 시작 | 충전 횟수가 필요 누름 수(50)에 닿으면 바로 시작한다 | 피버 규칙 2 |
| 판정 순서 | 대미지를 정한 뒤 충전한다. 50번째 누름은 보통 대미지다 | 피버 규칙 3 |
| 효과 | 피버 중에는 직접 누름과 자동 공격 모두 대미지 × 2. 충전하지 않는다 | 피버 규칙 4, 5 |
| 끝 | 7초(게임 시간)가 지나면 끝나고 충전이 0이 된다 | 피버 규칙 6, 7 |
| 저장 | 저장하지 않는다. 씬에 들어올 때마다 0%에서 시작한다 | 피버 규칙 8, 9 |
| 기획 값 | 필요 누름 수 50, 지속 시간 7초, 배율 2. 데이터 에셋에 둔다 | 기획 값 |
| 화면 | `Fill`·`Percent`로 충전을, `Banner`로 피버 중임을 보인다. 피버 중에는 `Fill`이 남은 시간만큼 줄고 `Percent`가 "MAX!", 화면이 붉다 | 화면 흐름 |

### 대상 화면과 에셋

- 프리팹: `Assets/10.UI/Prefabs/UI_FeverGauge.prefab` (`Gauge`, `Fill`, `Percent`, `Icon`, `Frame`, `Banner`, `Label`)
- 데이터: `Assets/11.Data/FeverSpec.asset` (새로 만든다)
- 코드: `Assets/01.Scripts/OutGame/Fever/`, `Assets/01.Scripts/UI/Fever/` (파일 구성은 ADR-1). 대미지를 만드는 `InGame/Click/Clicker.cs`, `AutoClicker.cs`를 고친다

## 2. 사용자 스토리

각 스토리의 세부 동작은 `spec-fixed.md`의 해당 절을 따른다.

### US-1. 게이지가 차는 것을 보기

플레이어로서, 카피바라를 누를수록 피버 게이지가 차오르는 것을 보고 싶다.

- [ ] 카피바라를 직접 누를 때마다 `Fill`이 2%씩 차고 `Percent`가 "2%", "4%"…로 오른다.
- [ ] 오리의 자동 공격과 카피바라 밖을 누른 것으로는 차지 않는다.
- [ ] 게임에 들어오면 0%에서 시작한다.

### US-2. 피버 모드 들어가기

플레이어로서, 게이지를 가득 채우면 피버 모드가 시작되는 것을 바로 알고 싶다.

- [ ] 50번째 누름 뒤 `Percent`가 "100%"가 되고 「FEVER MODE」 `Banner`가 켜진다.
- [ ] 피버 중에는 눌러도 게이지가 다시 차지 않는다.

### US-3. 피버 중 두 배로 벌기

플레이어로서, 피버 중에는 같은 공격으로 골드를 두 배로 벌고 싶다.

- [ ] 피버 중 직접 누름과 자동 공격의 대미지 플로터가 두 배 값을 띄우고, 골드도 그만큼 는다.
- [ ] 게이지를 채운 50번째 누름은 보통 대미지다.
- [ ] 피버 중 업그레이드를 사면 바뀐 파워의 두 배가 된다.

### US-4. 피버가 끝나고 다시 모으기

플레이어로서, 피버가 끝나면 다시 게이지를 모아 다음 피버를 노리고 싶다.

- [ ] 7초가 지나면 `Banner`가 꺼지고 게이지가 0%가 된다. 대미지는 보통으로 돌아온다.
- [ ] 다음 누름부터 다시 2%씩 찬다.

### US-5. 피버 값 조정하기

기획자로서, 코드를 고치지 않고 필요 누름 수, 피버 지속 시간, 피버 배율을 바꾸고 싶다.

- [ ] `Assets/11.Data/FeverSpec.asset`의 값을 바꾸면 다음 Play부터 그 값으로 동작한다.
- [ ] 값이 조건(필요 누름 수 1 이상, 지속 시간 0 초과, 배율 1 이상)을 벗어나면 시작할 때 어느 값이 잘못됐는지 적힌 오류 로그가 남는다. 값을 고칠 때까지 클릭과 자동 공격이 동작하지 않는다 (ADR-6).

### US-6. 피버 중임과 남은 시간을 한눈에 보기

플레이어로서, 피버 중임을 화면 전체로 느끼고 피버가 얼마나 남았는지 보고 싶다.

- [ ] 피버 중에는 게임 화면이 반투명하게 붉어지고, 피버가 끝나면 원래 색으로 돌아온다.
- [ ] 피버 중에는 `Fill`이 가득 찬 데서 시작해 남은 시간만큼 줄어들고, 끝날 때 비어 있다.
- [ ] 피버 중에는 `Percent`가 "MAX!"를 보인다.

## 3. 기술 결정

`spec-fixed.md` 「기술 결정 TODO」를 ADR로 옮긴다. 구조는 ADR-1에서 A안(엔티티)으로 정했다. 구조만으로 정할 수 없던 것(ADR-2, ADR-3의 곱하는 곳과 순서, ADR-6의 실패 시 동작, ADR-7)은 사람이 "남은 TODO는 추천대로"라고 정했다. 해당 ADR에 **(추천대로 정함)** 을 적어 둔다.

### ADR 목록

| ADR | 주제 | spec-fixed TODO | 상태 |
| --- | --- | --- | --- |
| ADR-1 | 파일, 폴더, 이름 구성 (전체 구조) | 1 | 결정 |
| ADR-2 | 누가 충전하는가 | 2 | 결정 (추천대로) |
| ADR-3 | 대미지 배율을 곱하는 곳과 판정 순서 | 3 | 결정 (일부 추천대로) |
| ADR-4 | 남은 피버 시간을 줄이는 곳 | 4 | 결정 |
| ADR-5 | 변경 이벤트의 모양 | 5 | 결정 |
| ADR-6 | 기획 값 검사 위치와 실패 시 동작 | 6 | 결정 (일부 추천대로) |
| ADR-7 | `UI_FeverGauge`의 자리 | 7 | 결정 (추천대로) |
| ADR-8 | 피버 중 표시 (붉은 화면, 줄어드는 게이지, MAX) | — | 결정 |

### ADR-1. 파일, 폴더, 이름 구성 (전체 구조)

- 상태: 결정
- 관련: 「데이터 구조」·「저장」·「화면 흐름」 절 전체, 기술 결정 TODO 1
- **Context**
  - 피버 기능을 만들 구조로 세 안을 비교했다.
    - A안(엔티티): `Upgrade`·`Attendance`처럼 바뀌는 엔티티가 충전 횟수와 남은 시간을 들고 메서드로만 바뀐다.
    - B안(값 객체): `Currency`처럼 바뀌지 않는 `FeverState`를 새로 만들어 바꿔 끼운다.
    - C안(서비스): `IAuthService`처럼 판정과 시간 계산을 서비스 뒤에 숨긴다.
  - 피버는 저장하지 않으므로 어느 안이든 5계층(Repository)이 없다. 다른 도메인의 상태를 함께 바꾸는 시나리오도 없어 2계층(UseCase)도 없다.
- **Decision**
  - A안을 고른다. 출석과 같은 모양이기 때문이다. `Fever` 엔티티가 충전 횟수와 남은 피버 시간을 들고, 시간은 지난 초를 인자로 받는다. `FeverManager`가 엔티티를 들고 바뀌면 알린다.
  - 파일 구성 (`Assets/01.Scripts/` 기준):

    | 계층 | 파일 | 하는 일 | 출석에서 대응하는 것 |
    | --- | --- | --- | --- |
    | 4.Domain | `OutGame/Fever/4.Domain/Fever.cs` | 엔티티. 충전, 시작, 시간 감소, 끝, 대미지 배율 규칙 | `Attendance` |
    | 4.Domain | `OutGame/Fever/4.Domain/IReadOnlyFever.cs` | 읽기 전용 인터페이스 | `IReadOnlyAttendance` |
    | 4.Domain | `OutGame/Fever/4.Domain/FeverSpec.cs` | `[Serializable]` 기획 값. 필요 누름 수, 지속 시간, 배율 | `AttendanceReward` |
    | 4.Domain | `OutGame/Fever/4.Domain/FeverSpecSO.cs` | `FeverSpec` 하나를 담은 ScriptableObject | `AttendanceRewardTableSO` |
    | 3.Manager | `OutGame/Fever/3.Manager/FeverManager.cs` | 상태를 들고 바꾸는 유일한 창구. 시간을 넘긴다 (ADR-4) | `AttendanceManager` |
    | 1.UI | `UI/Fever/UI_FeverGauge.cs` | `Fill`, `Percent`, `Banner` 그리기 | `UI_AttendanceButton` |
    | 테스트 | `Tests/Editor/Fever/FeverTests.cs` | 엔티티 규칙 EditMode 테스트 | `Tests/Editor/Attendance/AttendanceTests.cs` |
    | 데이터 | `Assets/11.Data/FeverSpec.asset` | 기획 값 50, 7, 2 | `Assets/11.Data/AttendanceRewardTable.asset` |

  - `FeverSpec`이 여는 것: `int RequiredClicks`, `float Duration`, `double Multiplier`. 테스트에서 만들 수 있게 값을 받는 생성자를 둔다(`AttendanceReward`와 같다).
  - `IReadOnlyFever`가 여는 것: `int ChargeCount`, `float RemainingTime`, `bool IsActive`(`RemainingTime > 0`), `float ChargeRatio`, `int ChargePercent`(버림), `double DamageMultiplier`.
  - `Fever`가 더 여는 것: 생성자 `Fever(FeverSpec spec)`(충전 0, 남은 시간 0으로 시작), `void Charge()`, `void Tick(float deltaTime)`.
  - `FeverManager : SingletonBehaviour<FeverManager>`가 여는 것: `IReadOnlyFever Fever`, `double DamageMultiplier`, `void Charge()`, `event Action OnFeverChanged`(ADR-5). `[SerializeField] private FeverSpecSO _spec`으로 기획 값을 받는다. GameScene의 `--- Manager ---` 아래에 둔다.
  - 기존 파일에서 바뀌는 곳: `InGame/Click/Clicker.cs`, `InGame/Click/AutoClicker.cs` (ADR-2, ADR-3). `SaveManager`와 `Capybara`는 고치지 않는다.
- **Alternatives**
  - **B안 (값 객체)**: 고르지 않았다. EditMode 테스트의 쉬움은 A안과 같지만, 매 프레임 새 값을 만들고 매니저가 바뀌었는지 비교하는 코드가 더 든다. 출석과 모양이 달라 읽고 검수하는 비용도 든다.
  - **C안 (서비스)**: 고르지 않았다. 갈아 끼울 저장 매체나 서버가 없는데 인터페이스를 미리 만드는 셈이라 CLAUDE.md 「과도하게 추상화하지 않는다」에 걸린다.
- **Consequences**
  - 좋은 점: 파일마다 출석에 대응하는 파일이 있어 나란히 놓고 읽고 검수할 수 있다.
  - 좋은 점: 피버 규칙이 모두 `Fever`에 있어 `spec-fixed.md`의 테스트 목록을 그대로 EditMode로 확인할 수 있다.
  - 단점: 피버는 클릭과 붙어 있는 인게임 동작인데 코드는 `OutGame/Fever/`에 있다. `ingame.md`의 "인게임 코드는 매니저를 바로 참조한다" 규칙으로 `Clicker`가 `FeverManager`를 부른다.
  - 단점: 엔티티가 바뀌는 객체라 매니저 안에서는 잘못 바꿀 수 있다. 바깥에는 `IReadOnlyFever`로만 넘겨 막는다.
  - 단점: 매니저의 시간 감소, 이벤트, UI 표시는 EditMode가 아니라 Play로 확인해야 한다.

### ADR-2. 누가 충전하는가

- 상태: 결정 (추천대로 정함)
- 관련: 피버 규칙 1, 3, 기술 결정 TODO 2, ADR-3
- **Context**
  - 직접 누름으로 카피바라를 맞혔을 때만 `FeverManager.Charge()`를 불러야 한다. 자동 공격과 빗나간 누름은 충전하지 않는다.
  - 맞힌 것을 아는 곳은 두 곳이다. `Clicker`(맞힌 뒤 `capybara.Hit`을 부름)와, `Capybara` 아래에 붙어 `ClickInfo`를 받는 `IFeedback` 컴포넌트다.
  - `Capybara`와 `FeedbackContainer`는 고치지 않는다(`ingame.md`).
- **Decision**
  - `Clicker.HandleClick`이 카피바라를 맞힌 분기에서 `capybara.Hit(clickInfo)` 바로 뒤에 `FeverManager.Instance.Charge()`를 부른다.
  - `AutoClicker`는 `Charge()`를 부르지 않는다. 그래서 자동 공격은 충전하지 않는다.
  - 카피바라를 맞히지 못한 누름은 그 분기에 들어가지 않으므로 충전하지 않는다.
- **Alternatives**
  - `IFeedback`을 구현한 `FeverChargeFeedback`을 `Capybara` 자식에 붙이고 `ClickType.Manual`일 때 충전하기: 고르지 않았다. `IFeedback`은 연출을 위한 자리인데 게임 상태를 바꾸게 된다. 또 `FeedbackContainer`가 연출을 부르는 순서에 판정 순서가 기대게 되어 순서가 코드에 드러나지 않는다.
- **Consequences**
  - 좋은 점: 배율 때문에 `Clicker`는 어차피 고치므로 고치는 파일이 늘지 않는다. 판정 순서가 한 메서드 안에 보인다(ADR-3).
  - 단점: `Clicker`가 `FeverManager`를 알게 된다. `ingame.md`의 "인게임 코드는 매니저를 바로 참조한다" 예외에 맞는다.
  - 단점: 나중에 직접 누름을 만드는 다른 입력(예: 다른 클릭 방식)이 생기면 그곳에서도 `Charge()`를 불러야 한다.

### ADR-3. 대미지 배율을 곱하는 곳과 판정 순서

- 상태: 결정 (곱하는 곳과 순서는 추천대로 정함)
- 관련: 피버 규칙 3, 5, 기술 결정 TODO 3, ADR-2
- **Context**
  - 대미지는 `Clicker`와 `AutoClicker`가 `UpgradeManager`의 파워를 읽어 `ClickInfo`를 만들 때 정해진다. `Capybara.Hit`은 그 대미지로 골드를 더하고 연출을 재생한다.
  - 피버 규칙 3은 "대미지를 정한 뒤 충전"이다. 충전 쪽이 먼저 불리면 50번째 누름이 두 배가 된다.
- **Decision**
  - 배율은 `FeverManager.DamageMultiplier`에서 읽는다. 값은 `Fever.DamageMultiplier`(피버 중이면 피버 배율, 아니면 1)이다. A안 구조에서 정해진다.
  - `Clicker`와 `AutoClicker`가 `ClickInfo`를 만들 때 대미지를 `파워 × FeverManager.Instance.DamageMultiplier`로 곱한다.
    - `Clicker`: `UpgradeManager.Instance.ClickPower * FeverManager.Instance.DamageMultiplier`
    - `AutoClicker`: `UpgradeManager.Instance.AutoPower * FeverManager.Instance.DamageMultiplier`
  - `Clicker.HandleClick`의 순서는 **① 배율을 곱해 `ClickInfo`를 만든다 → ② `capybara.Hit(clickInfo)` → ③ `FeverManager.Instance.Charge()`** 다. 50번째 누름은 ①에서 배율 1로 정해진 뒤 ③에서 피버가 시작되므로 보통 대미지다.
  - 판정 순서는 클래스 사이의 호출 순서라 EditMode로 확인할 수 없다. Play로 확인한다.
- **Alternatives**
  - `Capybara.Hit` 안에서 배율을 곱하기: 고르지 않았다. `Capybara`는 고치지 않는다(`ingame.md`).
  - `UpgradeManager.ClickPower`·`AutoPower`에 배율을 넣기: 고르지 않았다. 업그레이드 도메인이 피버를 알게 되고, 업그레이드 창의 파워 표시까지 두 배로 바뀐다.
  - `Hit` 전에 `Charge()`를 부르기: 고르지 않았다. 50번째 누름이 두 배가 되어 피버 규칙 3에 어긋난다.
- **Consequences**
  - 좋은 점: 대미지를 만드는 두 곳에서만 곱하므로, 골드·대미지 플로터·연출이 모두 같은 두 배 값을 받는다.
  - 단점: 대미지를 만드는 곳이 늘면 그곳에서도 배율을 곱해야 한다.
  - 단점: 판정 순서(50번째 누름은 보통 대미지)는 Play로만 확인한다. 정의서는 테스트 목록에서 이것을 빼 두었으므로 규칙과 어긋나지는 않는다. 「정의서와 다른 곳」에 적어 둔다.

### ADR-4. 남은 피버 시간을 줄이는 곳

- 상태: 결정
- 관련: 피버 규칙 6, 7, 기술 결정 TODO 4
- **Context**
  - 남은 피버 시간은 게임 시간으로 줄어야 한다. 도메인은 Unity를 모르므로 `Time.deltaTime`을 직접 읽을 수 없다.
  - 출석은 매니저가 오늘 날짜를 정해 도메인에 넘긴다.
- **Decision**
  - `FeverManager`의 `private void Update()`가 매 프레임 `_fever.Tick(Time.deltaTime)`을 부른다. 출석에서 매니저가 날짜를 넘기는 것과 같은 모양이다.
  - 피버가 아닐 때도 부른다. `Fever.Tick`은 피버가 아니면 아무것도 하지 않는다. 판단을 도메인 한 곳에 둔다.
  - 남은 시간이 0 이하가 되면 `Tick` 안에서 피버를 끝내고 충전을 0으로 만든다. 넘친 시간은 버린다.
- **Alternatives**
  - 피버일 때만 `Tick`을 부르기: 고르지 않았다. 매니저와 도메인 두 곳이 "피버 중인가"를 판단하게 된다.
  - 코루틴이나 `Invoke`로 7초 뒤 끝내기: 고르지 않았다. 시간 규칙이 도메인 밖으로 나가 EditMode로 확인할 수 없다.
- **Consequences**
  - 좋은 점: 시간 감소와 끝 판정을 `Tick(지난 초)`로 EditMode에서 확인할 수 있다.
  - 단점: 피버가 아닐 때도 매 프레임 호출이 하나 든다. 비용은 무시할 만하다.
  - 단점: `Time.timeScale`을 바꾸면 피버 시간도 함께 바뀐다. 지금은 `timeScale`을 바꾸는 기능이 없다.

### ADR-5. 변경 이벤트의 모양

- 상태: 결정
- 관련: 「화면 흐름」, 기술 결정 TODO 5, ADR-4
- **Context**
  - 화면은 충전할 때, 피버가 시작할 때, 끝날 때 다시 그려야 한다. 남은 시간은 화면에 없으므로 매 프레임 알리지 않는다.
  - 출석은 `event Action OnAttendanceChanged` 하나로 알리고 UI가 매니저의 값을 다시 읽는다.
- **Decision**
  - `FeverManager`에 `public event Action OnFeverChanged` 하나를 둔다. 출석과 같은 모양이다.
  - `FeverManager.Charge()`는 `_fever.Charge()` 뒤에 언제나 알린다. 피버 중이라 바뀐 것이 없어도 알린다(다시 그려도 같은 화면이다).
  - `Update`는 `Tick` 전후의 `IsActive`를 비교해 달라졌을 때만 알린다. 그래서 피버가 끝나는 프레임에만 알린다.
  - `UI_FeverGauge`는 `OnEnable`에서 구독하고 바로 한 번 그리며, `OnDisable`에서 해제한다.
- **Alternatives**
  - 충전·시작·끝 이벤트를 나누기: 고르지 않았다. 지금 화면은 세 경우 모두 같은 값(`ChargeRatio`, `ChargePercent`, `IsActive`)을 다시 읽으면 되므로 나눌 이유가 없다.
  - `Charge`가 바뀌었는지(`bool`)를 돌려주게 해 바뀔 때만 알리기: 고르지 않았다. 요청에 없는 반환값이 늘고, 다시 그리는 비용은 작다.
- **Consequences**
  - 좋은 점: 구독자가 하나만 구독하면 되고 출석 UI와 같은 모양이다.
  - 단점: 피버 중 누름마다 바뀐 것이 없어도 알린다. 화면이 같은 값으로 다시 그린다.
  - 단점: 나중에 시작 순간에만 연출을 넣으려면 UI가 직전 `IsActive`를 들고 비교하거나 이벤트를 나눠야 한다.
  - 바뀜: ADR-8에서 피버 중에는 `Update`가 매 프레임 알리도록 바꾼다.

### ADR-6. 기획 값 검사 위치와 실패 시 동작

- 상태: 결정 (실패 시 동작은 추천대로 정함)
- 관련: 「기획 값」, 기술 결정 TODO 6
- **Context**
  - 필요 누름 수 1 이상, 지속 시간 0 초과, 배율 1 이상이어야 한다. 벗어나면 시작할 때 오류 로그를 남긴다(정의서).
  - `outgame.md`는 엔티티가 생성자에서 기획 값과 상태를 검사한다고 정한다. `UpgradeManager`는 테이블이 잘못되면 `OnAwake`에서 예외를 던진다.
- **Decision**
  - `Fever(FeverSpec spec)` 생성자가 세 조건을 검사하고, 벗어나면 `ArgumentException`을 던진다. A안 구조(엔티티 규칙)에서 정해진다. EditMode로 확인한다.
  - `FeverManager.OnAwake`는 `UpgradeManager`처럼 예외를 잡지 않는다.
    - `_spec`(`FeverSpecSO`)이 연결되지 않았으면 `InvalidOperationException`을 던진다.
    - 기획 값이 잘못됐으면 `Fever` 생성자의 `ArgumentException`이 그대로 올라간다. 메시지에 어느 값이 조건을 벗어났는지 적는다.
    - 예외는 Unity Console에 오류로 남는다. 이것이 정의서의 「시작할 때 오류 로그」다.
- **Alternatives**
  - `FeverSpecSO.OnValidate`에서만 검사하기: 고르지 않았다. 에디터에서만 돌고 EditMode 테스트로 확인할 수 없다.
  - 예외를 잡아 오류 로그만 남기고 피버를 끄기(배율 1, 충전 안 함): 고르지 않았다. 게임이 겉보기에 멀쩡해 기획 값 오류를 놓치기 쉽다. `UpgradeManager`와 처리 방식이 달라진다.
- **Consequences**
  - 좋은 점: 잘못된 기획 값으로 만든 `Fever`가 없으므로, 0으로 나누기(`ChargeRatio`) 같은 문제가 생기지 않는다.
  - 좋은 점: Play를 누르자마자 Console에 무엇이 잘못됐는지 보인다.
  - 단점: Unity가 직렬화로 채우는 `FeverSpec`은 생성자를 거치지 않으므로 `FeverSpec` 자체는 잘못된 값을 들 수 있다. `Fever`를 만들 때에야 알 수 있다.
  - 단점: 기획 값이 잘못되면 `FeverManager`의 `Fever`가 없으므로, 그 뒤 `Clicker`·`AutoClicker`가 `DamageMultiplier`를 읽을 때마다 오류가 나서 클릭과 자동 공격이 동작하지 않는다. 기획 값을 고칠 때까지 게임을 할 수 없다.
  - 정의서 변경: 「엣지 케이스」의 "기획 값이 조건을 벗어남 → 동작은 기술 결정 TODO 6"을 "시작할 때 예외로 오류 로그를 남기고, 기획 값을 고칠 때까지 클릭과 자동 공격이 동작하지 않는다"로 바꾼다.

### ADR-7. `UI_FeverGauge`의 자리

- 상태: 결정 (추천대로 정함)
- 관련: 「화면 흐름」 배치, 기술 결정 TODO 7
- **Context**
  - 정의서는 "HUD 아래에 놓은 `UI_FeverGauge` 프리팹을 쓴다"고 적었다.
  - 지금 `UI_FeverGauge`는 GameScene에만 놓여 있고(아직 커밋 전), `HUD.prefab` 안에는 없다.
- **Decision**
  - `UI_FeverGauge` 인스턴스를 `HUD.prefab` 안의 자식으로 넣는다(중첩 프리팹). 프리팹 수정은 Unity Editor로 한다.
  - GameScene에 따로 놓인 `UI_FeverGauge` 인스턴스는 HUD 안으로 옮기고, 씬에 두 개가 남지 않게 한다.
  - `UI_FeverGauge.cs`는 `UI_FeverGauge` 프리팹 루트에 붙이고, `Fill`(Image), `Percent`(TextMeshProUGUI), `Banner`(GameObject)를 `[SerializeField]`로 연결한다.
- **Alternatives**
  - 씬의 HUD 인스턴스 아래에만 두기: 고르지 않았다. HUD 프리팹과 씬이 따로 놀아, HUD를 다시 놓거나 다른 씬에서 쓰면 게이지가 빠진다.
- **Consequences**
  - 좋은 점: 정의서의 「HUD 아래」와 맞고, HUD를 쓰는 곳이면 게이지가 함께 따라온다.
  - 단점: `HUD.prefab`을 고치므로 HUD를 다른 기능에서 함께 고치는 중이면 충돌할 수 있다.
  - 단점: 지금 커밋 전인 GameScene의 변경(`UI_FeverGauge` 배치)을 되돌리거나 정리해야 한다.

### ADR-8. 피버 중 표시 (붉은 화면, 줄어드는 게이지, MAX)

- 상태: 결정
- 관련: 「화면 흐름」, US-6, ADR-5, ADR-7
- **Context**
  - 피버 중에 화면을 붉게 하고, 게이지가 남은 시간만큼 줄어들고, `Percent`를 "MAX!"로 바꾸기로 했다.
  - 게이지가 줄어드는 것을 그리려면 화면이 매 프레임 다시 그려야 한다. `outgame.md`는 UI가 `Update`에서 값을 읽지 못하게 한다.
  - `UI_FeverGauge`·`HUD` 프리팹에는 화면 전체를 붉게 칠할 오브젝트가 없다.
- **Decision**
  - 4.Domain: `IReadOnlyFever`에 `float RemainingRatio`(남은 피버 시간 ÷ 피버 지속 시간, 피버가 아니면 0)를 더한다. `ChargeRatio`는 그대로 충전 비율이다.
  - 3.Manager: `FeverManager.Update`는 `Tick` 뒤에 피버 중이거나 `IsActive`가 바뀌었으면 `OnFeverChanged`를 알린다. 피버가 아닐 때는 지금처럼 알리지 않는다.
  - 1.UI: `UI_FeverGauge.Refresh`가 피버 중이면 `Fill`을 `RemainingRatio`로, `Percent`를 "MAX!"로 그리고 붉은 막을 켠다. 피버가 아니면 지금처럼 그리고 막을 끈다.
  - 붉은 막: `HUD.prefab` 루트의 첫 자식으로 `FeverTint`(Image)를 Unity Editor로 더한다. 화면 전체에 늘이고, 색은 빨강(255, 0, 0), 알파 0.25, `Raycast Target` 끔, 처음에는 꺼 둔다. 첫 자식이라 HUD의 다른 UI 뒤, 게임 화면 앞에 그려진다.
  - `UI_FeverGauge`에 `[SerializeField] private GameObject _screenTint`를 더하고, `HUD.prefab` 안의 `UI_FeverGauge` 인스턴스에서 `FeverTint`를 연결한다.
  - 게이지 막대 그림: 피버 중에는 `Fill`의 그림을 이미 있는 `FeverGaugeFill_Fever.png`(주황→노랑 그라데이션)로, 피버가 아니면 `Main_FeverGaugeFill.png`(초록)로 바꾼다. `UI_FeverGauge`의 `[SerializeField] private Sprite _normalFillSprite`, `_feverFillSprite`로 받는다.
- **Alternatives**
  - 이벤트를 나눠 시간 전용 이벤트(`OnFeverTick`)를 두기: 고르지 않았다. 구독자가 하나이고 다시 읽는 값이 같아 나눌 이유가 없다(ADR-5와 같은 까닭).
  - 붉은 막을 따로 구독하는 화면 스크립트로 두기: 고르지 않았다. 켜고 끄는 조건이 게이지와 같아 `UI_FeverGauge` 하나로 충분하다.
  - 게임 스프라이트 색이나 카메라 배경색을 바꾸기: 고르지 않았다. 사람이 HUD의 반투명 막을 골랐다.
- **Consequences**
  - 좋은 점: `outgame.md`의 「UI는 `Update`에서 값을 읽지 않는다」를 지키면서 게이지가 매 프레임 줄어든다.
  - 단점: 피버 중에는 매 프레임 이벤트가 나가 `UI_FeverGauge`가 다시 그린다. 7초 동안만이라 비용은 작다.
  - 단점: `HUD.prefab`을 고친다(ADR-7과 같은 충돌 가능성).

### 정의서에 반영할 것

| ADR | `spec-fixed.md`에서 바꿀 곳 | 바꿀 내용 |
| --- | --- | --- |
| ADR-6 | 「기획 값」 마지막 줄, 「엣지 케이스」 "기획 값이 조건을 벗어남" | "동작은 기술 결정 TODO 6" → "시작할 때 예외로 오류 로그를 남기고, 기획 값을 고칠 때까지 클릭과 자동 공격이 동작하지 않는다" |

## 4. Out of Scope

- 충전 횟수와 피버 상태 저장 (계정마다 따로 다룰 것도 없다)
- 자동 공격으로 게이지 충전
- 피버가 아닐 때 시간이 지나면 충전이 줄어드는 감소
- 피버 남은 시간 숫자 표시
- 트윈·사운드 등 피버 연출 (붉은 화면과 게이지가 줄어드는 표시는 ADR-8로 넣는다)
- 피버 배율·지속 시간을 늘리는 업그레이드
- 매크로 연타 막기 (한 프레임 한 번만 세는 기존 `Clicker` 동작만 쓴다)
- 서버 판정 (피버는 저장하지 않아 서버로 옮길 계획이 없다)
- 보너스 카피바라, 동료 등 피버와 맞닿는 다른 보너스 (CLAUDE.md 「만들지 않는 것」)

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 피버 | 게이지를 채워 잠깐 대미지를 늘리는 기능 전체 | `Fever`(도메인), `FeverManager` |
| 피버 게이지 | 직접 누른 횟수를 모아 피버를 여는 막대 | 프리팹 `UI_FeverGauge`의 `Gauge`, `Fill` |
| 충전 횟수 | 게이지에 모인 직접 누름의 수. 0~필요 누름 수 | `ChargeCount` |
| 충전 비율 | 충전 횟수 ÷ 필요 누름 수. 0~1. `Fill`의 채움 값이다 | `ChargeRatio` |
| 충전 퍼센트 | 충전 비율 × 100을 버림한 정수. 0~100. `Percent`에 "n%"로 보인다 | `ChargePercent` |
| 필요 누름 수 | 게이지가 가득 차는 충전 횟수. 기획 값 | `FeverSpec.RequiredClicks` |
| 피버 모드 / 피버 중 | 게이지가 가득 찬 뒤 지속 시간 동안의 상태 | `IsActive` |
| 피버 지속 시간 | 피버 모드가 이어지는 초. 기획 값 | `FeverSpec.Duration` |
| 남은 피버 시간 | 피버 중일 때 끝날 때까지 남은 초. 피버가 아니면 0 | `RemainingTime` |
| 남은 시간 비율 | 남은 피버 시간 ÷ 피버 지속 시간. 0~1. 피버 중 `Fill`의 채움 값이다 | `RemainingRatio` |
| 붉은 막 | 피버 중 게임 화면을 붉게 덮는 HUD의 반투명 Image | `HUD.prefab`의 `FeverTint` |
| 대미지 배율 | 공격 대미지에 곱하는 값. 피버 중이면 피버 배율, 아니면 1 | `DamageMultiplier` |
| 피버 배율 | 피버 중 대미지 배율. 기획 값 | `FeverSpec.Multiplier` |
| 피버 기획 값 | 필요 누름 수, 피버 지속 시간, 피버 배율을 담은 데이터 에셋 | `FeverSpec`, `FeverSpecSO` |
| 직접 누름 | 플레이어가 화면을 눌러 카피바라를 맞힌 공격 | `ClickType.Manual` |
| 자동 공격 | 오리가 일정 간격으로 카피바라를 때리는 공격 | `ClickType.Auto` |
