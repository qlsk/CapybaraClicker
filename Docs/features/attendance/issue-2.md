# 이슈 2. 오늘 출석 보상 받기

- 기준: [`issues.md`](issues.md) 이슈 2, [`prd.md`](prd.md) ADR-1(칸 수 계산), ADR-5(오늘 날짜), ADR-6(파일 구성)
- 상태: 시그니처 승인 / 시나리오 승인 (자율 루프)

## 시그니처

### `Attendance` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs`
- 종류: 엔티티
- 따르는 패턴: `Upgrade`

```csharp
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;

    public Attendance(int claimedCount, DateTime? lastClaimDate);

    public int ClaimedCount { get; private set; }
    public DateTime? LastClaimDate { get; private set; }

    public int GetClaimedCountOn(DateTime today);
    public bool CanClaim(DateTime today);
    public int GetClaimDay(DateTime today);
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | 없음. 이번 이슈에서는 출석 규칙 10 검사를 넣지 않는다(이슈 4) |
| `ClaimedCount`, `LastClaimDate` | 없음 |
| `GetClaimedCountOn(today)` | 없음. 이번 이슈에서는 바퀴 리셋 없이 `ClaimedCount`를 그대로 돌려준다(이슈 3에서 리셋을 넣는다) |
| `CanClaim(today)` | 없음. `LastClaimDate`가 `null`이거나 `today`와 다르면 `true`, 같으면 `false` (출석 규칙 3) |
| `GetClaimDay(today)` | 오늘 받을 수 없으면(`CanClaim(today)`가 `false`) `InvalidOperationException`. 받을 수 있으면 `GetClaimedCountOn(today) + 1` |
| `TryClaim(today)` | 오늘 받을 수 없으면 `false`를 돌려주고 상태를 바꾸지 않는다. 받을 수 있으면 `ClaimedCount`를 1 올리고 `LastClaimDate`를 `today`로 바꾼 뒤 `true` |

- 새로 정한 것: `GetClaimDay`가 받을 수 없을 때 던지는 `InvalidOperationException`(정의서는 "받을 수 있을 때 쓴다"고만 적었다)

### `IReadOnlyAttendance` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs`
- 종류: 읽기 전용 인터페이스
- 따르는 패턴: `IReadOnlyUpgrade`

```csharp
public interface IReadOnlyAttendance
{
    int ClaimedCount { get; }
    DateTime? LastClaimDate { get; }
    int GetClaimedCountOn(DateTime today);
    bool CanClaim(DateTime today);
    int GetClaimDay(DateTime today);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 전부 | `Attendance`의 같은 이름 멤버를 따른다. `TryClaim`은 열지 않는다(ADR-1) |

### `IDateProvider` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/IDateProvider.cs`
- 종류: 인터페이스 (ADR-5)

```csharp
public interface IDateProvider
{
    DateTime Today { get; }
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Today` | 없음 |

### `DeviceDateProvider` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/5.Repository/DeviceDateProvider.cs`
- 종류: 5계층 구현 (기기 시계)

```csharp
public class DeviceDateProvider : IDateProvider
{
    public DateTime Today { get; }   // => DateTime.Now.Date
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Today` | 없음 |

### `AttendanceManager` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/3.Manager/AttendanceManager.cs`
- 종류: 매니저 (`SingletonBehaviour<AttendanceManager>`)
- 따르는 패턴: `UpgradeManager`, `CurrencyManager`

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;   // 기존

    private Attendance _attendance;
    private IDateProvider _dateProvider;

    public IReadOnlyAttendance Attendance { get; }   // => _attendance
    public DateTime Today { get; }                   // => _dateProvider.Today
    public event Action OnAttendanceChanged;

    protected override void OnAwake();               // 기존 + new Attendance(0, null), new DeviceDateProvider()
    public AttendanceReward GetReward(int day);      // 기존 그대로
    public bool TryClaim();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnAwake()` | 보상 표가 없으면 `InvalidOperationException`(기존 그대로) |
| `Today` | 없음 |
| `TryClaim()` | 오늘 받을 수 없으면 `false`를 돌려주고 `OnAttendanceChanged`를 내지 않는다. 받으면 `_attendance.TryClaim(Today)` 뒤에 `OnAttendanceChanged`를 내고 `true` |

### `ClaimAttendanceUseCase` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs`
- 종류: 유스케이스
- 따르는 패턴: `PurchaseUpgradeUseCase`

```csharp
public class ClaimAttendanceUseCase
{
    public bool CanExecute();
    public bool Execute();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `CanExecute()` | 없음. `Attendance.CanClaim(Today)` 결과를 돌려준다 |
| `Execute()` | `CanExecute()`가 `false`이면 아무것도 바꾸지 않고 `false`. 받을 수 있으면 `CurrencyManager.Add(보상)` → `AttendanceManager.TryClaim()` 순서로 부르고 그 결과를 돌려준다 |

### `UI_AttendancePopup` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs`
- 종류: UI

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 기존 필드에 더함
    [SerializeField] private TextMeshProUGUI _messageText;   // MessageText

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase();

    private void Awake();                  // 기존 + ClaimButton 연결
    private void OnEnable();               // OnAttendanceChanged 구독 + Refresh()
    private void OnDisable();              // OnAttendanceChanged 해제
    private void OnClaimButtonClicked();   // _claimUseCase.Execute()
    private void Refresh();                // 칸 채우기, ClaimButton·MessageText, 연출 끄기
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 전부 | 없음. 참조가 비어 있는지는 Play로 확인한다 |

- 새로 정한 것: `Refresh()`(기존 `OnEnable`의 그리기 코드를 옮긴 이름), `OnClaimButtonClicked()`, `_messageText`

### `UI_AttendanceSlot` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs`
- 종류: UI

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    // 기존 필드에 더함
    [SerializeField] private GameObject _check;   // CheckIcon의 부모 Check

    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Show(reward, icon, isClaimed)` | `reward`가 `null`이면 `ArgumentNullException`(기존). `isClaimed`가 `true`이면 `Highlight`·`ReadyBg`·`Check`·`CheckIcon`을 켜고 `Sparkle`·`DoneCover`는 끈다. `false`이면 모두 끈다. `_readyBg`가 비어 있으면 건너뛴다 |

- 새로 정한 것: `isClaimed` 매개변수(받은 칸 판단은 호출하는 `UI_AttendancePopup`이 `GetClaimedCountOn(today)`로만 한다), `_check` 필드

### 이 이슈에서 다루지 않는 것

- 바퀴 리셋(출석 규칙 5): 이슈 3. 그 전에는 `ClaimedCount`가 7인 기록으로 `GetClaimDay`·`TryClaim`을 부르면 8일차가 되지만, 이번 이슈의 시나리오와 화면에서는 나오지 않는다
- 생성자의 규칙 10 검사, `IAttendanceRepository`, 저장: 이슈 4
- `Sparkle`·`Highlight` 등 받을 수 있음 연출과 `Confetti`: 이슈 5
- `RedDot`, `OnTodayRefreshed`: 이슈 6
- `IsRewardTableValid`, 보상 표 검사: 이슈 7

## 테스트 시나리오 (EditMode)

- 테스트 파일: `Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs`
- 대상: `4.Domain`의 `Attendance`. `IDateProvider`는 선언뿐이고 `DeviceDateProvider`는 5계층, `AttendanceManager`·`ClaimAttendanceUseCase`는 싱글톤을 쓰며 UI는 화면이라 시나리오로 만들지 않는다.
- 앞 이슈에서 이미 구현된 코드: 없음. `Attendance`는 이번에 새로 만들므로 `(이미 동작)`인 시나리오는 없다.

### `Attendance`

- [x] [정상] Attendance.CanClaim — 받은 적 없는 기록(0칸, 날짜 없음)에서 2026-12-08에 물으면 true다
- [x] [정상] Attendance.GetClaimDay — 받은 적 없는 기록(0칸, 날짜 없음)에서 2026-12-08에 물으면 1이다
- [x] [정상] Attendance.TryClaim — 받은 적 없는 기록(0칸, 날짜 없음)으로 2026-12-08에 수령하면 true이고 ClaimedCount는 1, LastClaimDate는 2026-12-08이다
- [x] [정상] Attendance.TryClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)으로 다음 날 2026-12-09에 수령하면 true이고 ClaimedCount는 2다
- [x] [정상] Attendance.CanClaim — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)에서 사흘 뒤 2026-12-11에 물으면 true다
- [x] [정상] Attendance.GetClaimDay — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)에서 사흘 뒤 2026-12-11에 물으면 3이다
- [x] [경계] Attendance 생성자 — 0칸, 날짜 없음(null)으로 만들면 ClaimedCount는 0, LastClaimDate는 null이다
- [x] [경계] Attendance 생성자 — 2칸, 2026-12-08로 만들면 ClaimedCount는 2, LastClaimDate는 2026-12-08이다
- [x] [경계] Attendance.CanClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)에서 같은 날 2026-12-08에 물으면 false다
- [x] [경계] Attendance.CanClaim — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)에서 과거 날짜 2026-12-05에 물으면 true다
- [x] [경계] Attendance.GetClaimDay — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)에서 과거 날짜 2026-12-05에 물으면 3이다
- [x] [경계] Attendance.GetClaimedCountOn — 2026-12-08에 3일차를 받은 기록(3칸, 2026-12-08)에서 다음 날 2026-12-09에 물으면 저장된 값 그대로 3이다 (바퀴 리셋은 이슈 3)
- [x] [경계] Attendance.TryClaim — 받은 적 없는 기록에서 같은 객체로 2026-12-08에 두 번 수령하면 첫 번째는 true, 두 번째는 false이고 ClaimedCount는 1이다
- [x] [예외] Attendance.TryClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)으로 같은 날 2026-12-08에 수령하면 false이고 ClaimedCount는 1, LastClaimDate는 2026-12-08 그대로다
- [x] [예외] Attendance.GetClaimDay — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)에서 같은 날 2026-12-08에 물으면 InvalidOperationException을 던진다
- [x] [경계] Attendance.CanClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)에 같은 날 시각이 붙은 2026-12-08 23:59를 물으면 false다 (출석 규칙 3의 같은 날 판단이 시각에 흔들리지 않는다)
- [x] [경계] Attendance.TryClaim — 받은 적 없는 기록에서 같은 객체로 2026-12-08, 2026-12-09 순서로 수령하면 둘 다 true이고 ClaimedCount는 2, LastClaimDate는 2026-12-09다 (이미 동작)
- [x] [경계] Attendance.GetClaimedCountOn — 받은 적 없는 기록(0칸, 날짜 없음)에서 2026-12-08에 물으면 0이다 (이미 동작)
- [x] [경계] Attendance.TryClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)으로 같은 날 시각이 붙은 2026-12-08 23:59에 수령하면 false이고 ClaimedCount는 1, LastClaimDate는 2026-12-08 그대로다 (이미 동작)
- [x] [경계] Attendance.TryClaim — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)으로 과거 날짜 2026-12-05에 수령하면 true이고 ClaimedCount는 3, LastClaimDate는 2026-12-05다 (이미 동작)

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| Given 받은 적 없는 출석 기록(0칸, 날짜 없음)일 때 When 2026-12-08에 받을 수 있는지 물으면 Then 받을 수 있고, 오늘 칸은 1일차다. | [정상] Attendance.CanClaim — 받은 적 없는 기록에서 2026-12-08에 물으면 true다 / [정상] Attendance.GetClaimDay — 같은 기록에서 1이다 |
| Given 받은 적 없는 출석 기록일 때 When 2026-12-08에 수령하면 Then 수령이 성공하고, 저장된 받은 칸 수는 1, 마지막 수령 날짜는 2026-12-08이다. | [정상] Attendance.TryClaim — 받은 적 없는 기록으로 2026-12-08에 수령하면 true, ClaimedCount 1, LastClaimDate 2026-12-08 |
| Given 2026-12-08에 1일차를 받은 기록일 때 When 같은 날 2026-12-08에 수령하면 Then 수령이 실패하고 기록은 바뀌지 않는다. | [예외] Attendance.TryClaim — 같은 날 수령하면 false이고 기록은 그대로다 |
| Given 2026-12-08에 1일차를 받은 기록일 때 When 다음 날 2026-12-09에 수령하면 Then 2일차를 받고 저장된 받은 칸 수는 2다. | [정상] Attendance.TryClaim — 다음 날 2026-12-09에 수령하면 true이고 ClaimedCount는 2다 |
| Given 2026-12-08에 2일차를 받은 기록일 때 When 사흘 뒤 2026-12-11에 받을 수 있는지 물으면 Then 받을 수 있고, 오늘 칸은 3일차다 (누적). | [정상] Attendance.CanClaim — 2026-12-11에 true / [정상] Attendance.GetClaimDay — 3 |
| Given 2026-12-08에 2일차를 받은 기록일 때 When 과거 날짜 2026-12-05에 받을 수 있는지 물으면 Then 받을 수 있다 (시계 조작을 막지 않음). | [경계] Attendance.CanClaim — 과거 날짜 2026-12-05에 물으면 true다 |

모든 EditMode 완료 조건에 시나리오가 있다. "확인 못 함"인 조건은 없다. 완료 조건에 없는 시나리오(생성자 값, `GetClaimDay` 예외, 과거 날짜 `GetClaimDay`, `GetClaimedCountOn`, 같은 객체 두 번 수령)는 경계·예외로 더했다.

## Play로 확인 (시나리오로 만들지 않음)

- [ ] Given Play를 막 시작해 오늘 받을 수 있을 때
  When 출석 창을 열면
  Then 7칸 모두 흰색이고 체크가 없으며, `ClaimButton`이 켜져 있고, "오늘 출석 보상을 받으세요."가 보인다.
- [ ] Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 누르면
  Then HUD의 골드가 100 늘고, 1일차 칸이 노랗게 강조되고 체크가 보이며, `ClaimButton`이 꺼지고 "내일 다시 와 주세요."가 보인다. 창은 열린 채로 남는다.
- [ ] Given 오늘 이미 받았을 때
  When 창을 닫았다 다시 열면
  Then 1일차 칸은 노란 강조와 체크가 남아 있고 `ClaimButton`은 꺼져 있다.
- [ ] Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 빠르게 여러 번 누르면
  Then 골드는 100만 늘어난다.
- [ ] Given 출석 창이 열려 있고 받을 수 있을 때 (수령 순서 확인)
  When 「보상 수령」을 누르면
  Then Console에 `CurrencyManager.Add`의 재화 로그가 출석 기록 변경(`OnAttendanceChanged`)보다 먼저 찍히고, `OnAttendanceChanged`를 받은 화면은 이미 늘어난 골드를 보여 준다.
  - `ClaimAttendanceUseCase`는 `CurrencyManager`와 `AttendanceManager` 싱글톤을 직접 부르므로 EditMode 테스트로 순서를 확인하지 않고 Play로 확인한다. 정의서와 다른 점이라 `prd.md` 「정의서와 다른 곳」에 적어 둔다.

## 자율 루프 STOP

- 날짜: 2026-12-08
- 단계: Verify
- 이유: EditMode 완료 조건 6개는 모두 MET이지만 `boundaryGaps` 3건이 남았다.
  - `Attendance.CanClaim`: 같은 날 다른 시각(2026-12-08 23:59)으로 물으면 DateTime 전체를 `!=`로 비교해 true가 된다. 지금은 `DeviceDateProvider`가 `.Date`를 줘서 드러나지 않는다.
  - `Attendance.TryClaim`: 같은 객체로 12-08, 12-09 두 번 수령해 `LastClaimDate`가 갱신되는지 확인하는 테스트가 없다.
  - `Attendance.GetClaimedCountOn`: 받은 적 없는 기록(0칸, null)에서 0을 돌려주는 테스트가 없다.
- 마지막 결과 JSON: Verify 단계 결과 (`status` OK, `editMode` 6/6 MET, `fakeImplementation` 비어 있음, `boundaryGaps` 3건)
- 제안 시나리오 (자율 루프는 스스로 더하지 않는다. 더할지는 사람이 정한다):
  - [x] [경계] Attendance.CanClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)에 같은 날 시각이 붙은 2026-12-08 23:59를 물으면 false다. 출석 규칙 3의 같은 날 판단이 시각에 흔들리지 않는지 확인하고, 구현이 `.Date` 비교를 하는지 드러낸다
  - [x] [경계] Attendance.TryClaim — 받은 적 없는 기록에서 같은 객체로 2026-12-08, 2026-12-09 순서로 수령하면 둘 다 true이고 ClaimedCount는 2, LastClaimDate는 2026-12-09다. 연속 수령에서 날짜가 갱신되는지 확인한다
  - [x] [경계] Attendance.GetClaimedCountOn — 받은 적 없는 기록(0칸, 날짜 없음)에서 2026-12-08에 물으면 0이다. 받은 적 없는 상태의 경계를 확인한다
- 남은 변경: 커밋하지 않음
  - ?? Attendance.cs(+.meta), IReadOnlyAttendance.cs(+.meta) (`4.Domain`)
  - ?? AttendanceTests.cs(+.meta)
  - ?? Docs/features/attendance/issue-2.md

## 자율 루프 STOP (2차)

- 날짜: 2026-12-08
- 단계: Verify (경계 시나리오 3개를 더해 Red·Green을 다시 돈 뒤)
- 앞 STOP의 3건은 해소됐다: 테스트 추가로 `CanClaim`의 시각 무시(구현 수정), 연속 수령의 `LastClaimDate` 갱신, 0칸 `GetClaimedCountOn`이 확인됐다. 전체 56개 통과.
- 이유: EditMode 완료 조건 6개는 모두 MET이지만 `boundaryGaps` 2건이 새로 남았다.
  - `Attendance.TryClaim`: 시각이 붙은 today를 그대로 `LastClaimDate`에 저장한다. 시각이 붙은 채 같은 날 다시 수령하면 false인지 확인하는 테스트가 없다.
  - `Attendance.TryClaim`: 과거 날짜(2026-12-05)로 수령하면 true이고 칸이 오르는지 확인하는 테스트가 없다(`CanClaim`·`GetClaimDay`만 과거 날짜 테스트가 있다).
- 제안 시나리오 (사람이 더할지 정한다):
  - [ ] [경계] Attendance.TryClaim — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)으로 같은 날 시각이 붙은 2026-12-08 23:59에 수령하면 false이고 ClaimedCount는 1, LastClaimDate는 2026-12-08 그대로다
  - [ ] [경계] Attendance.TryClaim — 2026-12-08에 2일차를 받은 기록(2칸, 2026-12-08)으로 과거 날짜 2026-12-05에 수령하면 true이고 ClaimedCount는 3, LastClaimDate는 2026-12-05다
- 남은 변경: 커밋하지 않음 (`Attendance.cs`, `IReadOnlyAttendance.cs`, `AttendanceTests.cs`와 각 `.meta`, `issue-2.md`)

## 자율 루프 STOP (3차)

- 날짜: 2026-12-08
- 단계: Verify (경계 시나리오 2개를 더해 Red·Green을 다시 돈 뒤)
- 앞 STOP(2차)의 2건은 해소됐다: 시각이 붙은 같은 날 `TryClaim`, 과거 날짜 `TryClaim`. 새 테스트 2개는 모두 처음부터 통과(이미 동작)했고 전체 58개 통과.
- 이유: EditMode 완료 조건 6개는 모두 MET이지만 `boundaryGaps` 3건이 새로 남았다. 셋 다 **시각이 붙은 DateTime**이라는 같은 주제다.
  - `Attendance.GetClaimDay`: 같은 날 시각이 붙은 값으로 물으면 예외를 던지는지 확인하는 테스트가 없다.
  - `Attendance.CanClaim`: `LastClaimDate` 쪽에 시각이 붙은 기록을 같은 날로 보는지 확인하는 테스트가 없다.
  - `Attendance.TryClaim`: 시각이 붙은 today를 `LastClaimDate`에 그대로 저장한다. 시각이 붙은 날짜로 수령한 뒤 같은 날 다시 수령하면 false인지 확인하는 테스트가 없다.
- 제안 시나리오 (사람이 더할지 정한다):
  - [ ] [경계] Attendance.GetClaimDay — 2026-12-08에 1일차를 받은 기록(1칸, 2026-12-08)에 같은 날 시각이 붙은 2026-12-08 23:59를 물으면 InvalidOperationException을 던진다
  - [ ] [경계] Attendance.CanClaim — 2026-12-08 10:00에 1일차를 받은 기록(1칸, 2026-12-08 10:00)에 2026-12-08 00:00을 물으면 false다
  - [ ] [경계] Attendance.TryClaim — 받은 적 없는 기록(0칸, 날짜 없음)으로 시각이 붙은 2026-12-08 10:00에 수령한 뒤 같은 날 2026-12-08 23:59에 다시 수령하면 첫 번째는 true, 두 번째는 false이고 ClaimedCount는 1이다
- 메모: 2·3차 STOP이 모두 「시각이 붙은 날짜」 주제다. `DeviceDateProvider`는 `DateTime.Now.Date`를 주므로 실제 입력에는 시각이 붙지 않는다(ADR-5). 시나리오를 계속 더하기보다 `Attendance`가 시각 없는 날짜만 받는 것을 전제로 하는지(또는 `TryClaim`이 `today.Date`로 저장하는지) 정하는 편이 낫다.
- 남은 변경: 커밋하지 않음 (`Attendance.cs`, `IReadOnlyAttendance.cs`, `AttendanceTests.cs`와 각 `.meta`, `issue-2.md`)

## 사람 결정 (3차 STOP 뒤)

- 날짜: 2026-12-08
- 결정: 선택 A. `Attendance`는 시각 없는 날짜(`IDateProvider.Today`, ADR-5)만 받는다고 전제한다. 3차 STOP의 `boundaryGaps` 3건(`GetClaimDay` 시각이 붙은 같은 날, `CanClaim`의 시각이 붙은 `LastClaimDate`, 시각이 붙은 날짜로 수령한 뒤 같은 날 재수령)은 시나리오로 더하지 않고 건너뛴다. Verify는 이 결정으로 통과한 것으로 보고 Refactor로 간다.

## 자율 루프 결과

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| Check | OK | |
| Scenarios | OK | 정상 6 / 경계 12 / 예외 2 (경계 5개는 Verify 지적으로 더함) |
| Red | OK | 처음 15개는 구현 없음으로 실패, 이어 더한 3개 중 1개는 있는 코드가 아직 안 함, 나머지는 처음부터 통과(이미 동작) |
| Green | OK | 전체 58개 통과. `CanClaim`이 시각을 무시하게 고침 |
| Verify | 사람 결정으로 통과 | EditMode 조건 6개 모두 MET. 시각이 붙은 DateTime 경계 3건은 선택 A로 건너뜀(「사람 결정」) |
| Refactor | OK | 고침 0, 건너뜀 2 (`DaysPerCycle`은 이슈 3에서 씀, `today.Date` 정규화는 동작 변경) |
| Commit | OK | |

### Play로 확인 (화면 연결 전)

- Given Play를 막 시작해 오늘 받을 수 있을 때 When 출석 창을 열면 Then 7칸 모두 흰색이고 체크가 없으며, `ClaimButton`이 켜져 있고, "오늘 출석 보상을 받으세요."가 보인다.
  - 출석 창을 열어 7칸이 흰색이고 체크가 없는지, `ClaimButton`이 켜져 있는지, 안내 문구가 보이는지 본다.
- Given 출석 창이 열려 있고 받을 수 있을 때 When 「보상 수령」을 누르면 Then HUD의 골드가 100 늘고, 1일차 칸이 노랗게 강조되고 체크가 보이며, `ClaimButton`이 꺼지고 "내일 다시 와 주세요."가 보인다. 창은 열린 채로 남는다.
  - 골드가 100 느는지, 1일차 칸의 강조와 체크, 꺼진 버튼, 안내 문구, 열린 창을 본다.
- Given 오늘 이미 받았을 때 When 창을 닫았다 다시 열면 Then 1일차 칸은 노란 강조와 체크가 남아 있고 `ClaimButton`은 꺼져 있다.
  - 창을 닫았다 다시 열어 강조와 체크가 남고 버튼이 꺼져 있는지 본다.
- Given 출석 창이 열려 있고 받을 수 있을 때 When 「보상 수령」을 빠르게 여러 번 누르면 Then 골드는 100만 늘어난다.
  - 연타해도 HUD 골드가 100만 느는지 본다.
- Given 출석 창이 열려 있고 받을 수 있을 때 (수령 순서 확인) When 「보상 수령」을 누르면 Then Console에 `CurrencyManager.Add`의 재화 로그가 `OnAttendanceChanged`보다 먼저 찍히고, 화면은 이미 늘어난 골드를 보여 준다.
  - Console 로그 순서와, 이벤트를 받은 화면이 이미 늘어난 골드를 보여 주는지 본다.

### 화면 연결 (이 루프가 하지 않음)

- `IDateProvider`, `DeviceDateProvider`, `AttendanceManager`, `ClaimAttendanceUseCase`
- `UI_AttendancePopup`(`Refresh()`, `OnClaimButtonClicked()`, `_messageText`), `UI_AttendanceSlot`(`Show(reward, icon, isClaimed)`, `_check`)와 씬·프리팹 연결
