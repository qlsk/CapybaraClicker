# 이슈 4. 출석 기록 저장

- 기준: [`issues.md`](issues.md) 이슈 4, [`prd.md`](prd.md) ADR-2(규칙 10 강제 위치), ADR-4(로그인하지 않은 상태), ADR-6(파일 구성), ADR-7(즉시 저장과 dirty), [`spec-fixed.md`](spec-fixed.md) 출석 규칙 8~11
- 상태: 시그니처 승인 / 시나리오 승인 (자율 루프)

## 시그니처

### `Attendance` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs`
- 종류: 엔티티
- 따르는 패턴: `Upgrade` (생성자에서 상태를 검사해 예외를 던짐)
- 선언은 이슈 3과 같다. 생성자의 동작만 바뀐다.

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
| 생성자 | **이번에 바뀜** (출석 규칙 10, ADR-2). 검사 순서대로: `claimedCount`가 0~`DaysPerCycle`(7) 밖이면 `ArgumentOutOfRangeException`. `claimedCount`가 0인데 `lastClaimDate`가 있으면 `ArgumentException`. `claimedCount`가 1 이상인데 `lastClaimDate`가 `null`이면 `ArgumentException` |
| `ClaimedCount`, `LastClaimDate` | 없음 |
| `GetClaimedCountOn(today)` | 없음. 이슈 3 그대로 |
| `CanClaim(today)` | 없음. 이슈 2 그대로 |
| `GetClaimDay(today)` | 오늘 받을 수 없으면 `InvalidOperationException`. 이슈 2·3 그대로 |
| `TryClaim(today)` | 오늘 받을 수 없으면 `false`, 상태를 바꾸지 않는다. 이슈 3 그대로 |

### `IAttendanceRepository` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/IAttendanceRepository.cs`
- 종류: 저장소 인터페이스
- 따르는 패턴: `IUpgradeRepository`

```csharp
public interface IAttendanceRepository
{
    void Save(Attendance attendance);
    Attendance Load();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Save(attendance)` | 없음 (구현이 정한다) |
| `Load()` | 없음. 구현은 언제나 올바른 `Attendance`를 돌려준다 |

### `PlayerPrefsAttendanceRepository` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs`
- 종류: 저장소 구현
- 따르는 패턴: `PlayerPrefsUpgradeRepository` (생성자에서 이메일 검사, 키 앞말, 저장 후 `PlayerPrefs.Save()`, 생성 전 보정)

```csharp
public class PlayerPrefsAttendanceRepository : IAttendanceRepository
{
    public PlayerPrefsAttendanceRepository(string email);

    public void Save(Attendance attendance);
    public Attendance Load();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | `email`이 `null`이거나 빈 문자열이면 `ArgumentException` (`PlayerPrefsUpgradeRepository`와 같음) |
| `Save(attendance)` | 없음. `{이메일}_Attendance_ClaimedCount`(int)를 쓰고, `LastClaimDate`가 있으면 `{이메일}_Attendance_LastClaimDate`에 `yyyy-MM-dd`(InvariantCulture)로, 없으면 날짜 키를 지운다. 쓴 뒤 바로 `PlayerPrefs.Save()` |
| `Load()` | 없음. 칸 수 키가 없거나, 칸 수가 0~7 밖이거나, 날짜를 읽을 수 없거나, 칸 수와 날짜 유무가 규칙 10에 맞지 않으면 생성자에 넘기기 **전에** `new Attendance(0, null)`을 돌려준다(ADR-2) |

### `AttendanceManager` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/3.Manager/AttendanceManager.cs`
- 종류: 매니저 (`SingletonBehaviour<AttendanceManager>`)
- 따르는 패턴: `UpgradeManager` (저장소 `null`이면 `Save()` 건너뜀)

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 더하는 것
    private IAttendanceRepository _repository;
    public void Save();

    // 이번에 바뀌는 것
    protected override void OnAwake();

    // 그대로
    public IReadOnlyAttendance Attendance { get; }
    public DateTime Today { get; }
    public event Action OnAttendanceChanged;
    public AttendanceReward GetReward(int day);
    public bool TryClaim();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnAwake()` | 보상 표가 없으면 `InvalidOperationException`(이슈 1 그대로). `AccountManager.Instance.Email`이 없으면 경고 로그를 남기고 `_repository`를 `null`, 기록을 `new Attendance(0, null)`로 둔다. LoginScene은 열지 않는다(ADR-4). 이메일이 있으면 `new PlayerPrefsAttendanceRepository(email)`로 만들어 `Load()` |
| `Save()` | 없음. `_repository`가 `null`이면 아무것도 하지 않는다. 언제 부를지는 `SaveManager`가 정한다(ADR-7) |
| `TryClaim()` | 이슈 2 그대로. 스스로 저장하지 않는다 |

### `SaveManager` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Save/Manager/SaveManager.cs`
- 종류: 매니저 (`SingletonBehaviour<SaveManager>`)
- 따르는 패턴: 기존 `SaveManager`

```csharp
public class SaveManager : SingletonBehaviour<SaveManager>
{
    // 이번에 바뀌는 것
    private void OnEnable();   // AttendanceManager.OnAttendanceChanged += SaveAll 을 더한다
    private void OnDisable();  // 있을 때만 OnAttendanceChanged -= SaveAll 을 더한다
    private void SaveIfDirty(); // dirty일 때 SaveAll()을 부른다

    // 더하는 것 (ADR-7의 이름)
    private void SaveAll();    // 재화 → 출석 → 업그레이드 순서로 저장한 뒤 dirty를 끈다
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `SaveAll()` | 없음. dirty와 상관없이 `CurrencyManager.Save()` → `AttendanceManager.Save()` → `UpgradeManager.Save()` 후 `_isDirty = false` |
| `SaveIfDirty()` | 없음. dirty가 아니면 아무것도 하지 않는다 |
| `OnEnable()` / `OnDisable()` | 없음. `OnTodayRefreshed`는 구독하지 않는다(이슈 6에서 생기며, ADR-7). 저장 간격 타이머는 건드리지 않는다 |

### `IReadOnlyAttendance`, `IDateProvider`, `DeviceDateProvider`, `ClaimAttendanceUseCase`, UI (기존)

- 바뀌는 것 없음. 참고만 한다.

### 새로 정한 이름과 판단

- 새로 정한 이름: 없음. `IAttendanceRepository`, `PlayerPrefsAttendanceRepository`, `Save()`, `SaveAll()`, 키 이름은 ADR-6·ADR-7·spec-fixed.md에 있다. `_repository`는 `UpgradeManager`·`CurrencyManager`의 필드 이름을 따랐다.
- 생성자 예외 종류: ADR-2가 `ArgumentOutOfRangeException`, `ArgumentException` 둘을 적었다. 칸 수 범위 위반은 `ArgumentOutOfRangeException`(`Upgrade`의 레벨 범위와 같음), 칸 수와 날짜 유무가 맞지 않는 것은 `ArgumentException`으로 나눴다. 범위 검사를 먼저 한다(-1칸·날짜 없음은 `ArgumentOutOfRangeException`).
- `SaveManager`는 `OnAttendanceChanged`(`Action`)에 `SaveAll`을 바로 구독한다. 따로 처리 메서드를 두지 않는다.
- `PlayerPrefsAttendanceRepository` 생성자의 이메일 검사는 issues.md에 없지만 `PlayerPrefsUpgradeRepository`와 같은 모양으로 둔다. 매니저는 이메일이 없으면 저장소를 만들지 않으므로 화면 동작은 바뀌지 않는다.

### 이 이슈에서 다루지 않는 것

- `OnTodayRefreshed`, `RedDot`: 이슈 6
- `IsRewardTableValid`와 보상 표 검사: 이슈 7
- 받을 수 있음 연출, `Confetti`: 이슈 5
- 저장소의 보정, 매니저의 불러오기, `SaveManager`의 저장 순서: PlayerPrefs와 `SingletonBehaviour`를 쓰므로 시나리오로 만들지 않고 Play로 확인한다(ADR-2)

## 테스트 시나리오 (EditMode)

- 테스트 파일: `Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs` (이슈 2·3 테스트에 더함)
- 대상: `4.Domain`의 `Attendance` 생성자. `IAttendanceRepository`는 선언뿐이고, 저장소·매니저·`SaveManager`는 시나리오로 만들지 않는다.
- `(이미 동작)`: 이슈 3까지의 `Attendance.cs` 생성자가 값을 검사 없이 그대로 받으므로 처음부터 통과할 것으로 보이는 시나리오다.
- 이슈 2·3의 테스트는 모두 올바른 기록(0칸·날짜 없음, 1~7칸·2026-12-08)으로 만들므로 생성자 검사를 넣어도 계속 통과해야 한다.

### `Attendance`

- [x] [정상] Attendance 생성자 — 0칸·날짜 없음이면 예외 없이 만들어지고 ClaimedCount는 0, LastClaimDate는 null이다 (이미 동작)
- [x] [정상] Attendance 생성자 — 3칸·2026-12-08이면 예외 없이 만들어지고 ClaimedCount는 3, LastClaimDate는 2026-12-08이다 (이미 동작)
- [x] [경계] Attendance 생성자 — 1칸·2026-12-08이면 예외 없이 만들어진다 (이미 동작)
- [x] [경계] Attendance 생성자 — 7칸·2026-12-08이면 예외 없이 만들어진다 (이미 동작)
- [x] [예외] Attendance 생성자 — -1칸·날짜 없음이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance 생성자 — 8칸·2026-12-08이면 ArgumentOutOfRangeException을 던진다
- [x] [예외] Attendance 생성자 — 0칸·2026-12-08이면 ArgumentException을 던진다
- [x] [예외] Attendance 생성자 — 1칸·날짜 없음이면 ArgumentException을 던진다
- [x] [예외] Attendance 생성자 — 7칸·날짜 없음이면 ArgumentException을 던진다

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| Given 받은 칸 수가 -1이거나 8일 때 When `Attendance`를 만들면 Then 예외가 난다. | [예외] Attendance 생성자 — -1칸·날짜 없음이면 ArgumentOutOfRangeException / [예외] Attendance 생성자 — 8칸·2026-12-08이면 ArgumentOutOfRangeException |
| Given 받은 칸 수가 0이고 마지막 수령 날짜가 있을 때 When `Attendance`를 만들면 Then 예외가 난다. | [예외] Attendance 생성자 — 0칸·2026-12-08이면 ArgumentException |
| Given 받은 칸 수가 1 이상이고 마지막 수령 날짜가 없을 때 When `Attendance`를 만들면 Then 예외가 난다. | [예외] Attendance 생성자 — 1칸·날짜 없음이면 ArgumentException / [예외] Attendance 생성자 — 7칸·날짜 없음이면 ArgumentException |
| Given 0칸·날짜 없음, 또는 1~7칸·날짜 있음일 때 When `Attendance`를 만들면 Then 예외 없이 만들어진다. | [정상] Attendance 생성자 — 0칸·날짜 없음 / [정상] 3칸·2026-12-08 / [경계] 1칸·2026-12-08 / [경계] 7칸·2026-12-08 |
| 저장소의 보정과 매니저의 불러오기는 Play로 확인한다. 이슈 2·3의 EditMode 테스트도 계속 통과해야 한다. | 시나리오 없음(Play로 확인). 이슈 2·3 테스트는 기존 테스트로 확인한다 |

모든 EditMode 완료 조건에 시나리오가 있다. "확인 못 함"인 조건은 없다. 완료 조건에 없는 시나리오(만든 값이 그대로 들어가는지, 7칸·날짜 없음)는 정상·예외로 더했다.

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given 로그인해 오늘 1일차를 받았을 때
  When Play를 멈췄다가 같은 계정으로 다시 로그인해 출석 창을 열면
  Then 1일차가 체크된 채이고 `ClaimButton`은 꺼져 있으며, 받은 골드도 남아 있다.
- [x] Given 「보상 수령」을 누른 직후
  When 5초가 지나기 전에 Play를 멈추고 다시 시작하면
  Then 출석 기록과 재화가 모두 저장되어 있다.
- [x] Given 받을 수 있을 때 (저장 순서 확인)
  When 「보상 수령」을 누른 직후 PlayerPrefs를 확인하면
  Then 재화 키에는 보상이 더해진 금액이, 출석 키에는 늘어난 받은 칸 수가 저장되어 있다. 즉시 저장이 재화 → 출석 → 업그레이드 순서로 한 번에 일어난다(ADR-7).
- [x] Given A 계정이 오늘 1일차를 받았을 때
  When 로그아웃 후 B 계정으로 로그인해 출석 창을 열면
  Then B 계정은 1일차를 받을 수 있다.
- [x] Given 출석 기록이 없는 기존 계정(이 기능 이전에 가입)일 때
  When 로그인해 출석 창을 열면
  Then 1일차를 받을 수 있다.
- [x] Given PlayerPrefs의 `{이메일}_Attendance_ClaimedCount`를 3, 날짜 키를 지운 망가진 값으로 바꿨을 때
  When 로그인해 출석 창을 열면
  Then 체크가 없고 1일차를 받을 수 있다.
- [x] Given 업그레이드를 산 직후 수령했을 때
  When 바로 Play를 멈추고 다시 시작하면
  Then 업그레이드 레벨, 재화, 출석 기록이 모두 남아 있다.
- [x] Given LoginScene을 거치지 않고 GameScene에서 Play를 시작했을 때
  When 씬이 LoginScene으로 바뀌면
  Then Console에 `AttendanceManager`의 경고가 보이고, 출석 기록 키는 저장되지 않는다.

## 자율 루프 STOP

- 날짜: 2026-12-08
- 단계: Play (화면 연결과 Play 확인) — 화면 연결 시작 전
- 이유: 시그니처의 4.Domain 새 파일 `Assets/01.Scripts/OutGame/Attendance/4.Domain/IAttendanceRepository.cs`(`void Save(Attendance)`, `Attendance Load()`)가 없다. EditMode 시나리오가 생성자 검사만 다뤄 Red·Green이 이 인터페이스를 만들지 않았고, 4단계는 4.Domain을 고칠 수 없어 저장소 구현(`PlayerPrefsAttendanceRepository`)·`AttendanceManager` 저장·`SaveManager.SaveAll()` 연결을 하지 못했다. 코드·씬·프리팹 변경 없음, Play에 들어가지 않음.
- 마지막 결과 JSON:

```json
{"stage":"play","status":"STOP","wired":[],"sceneChanges":[],"play":[],"consoleErrors":[],"tests":{"passed":81,"failed":0},"testFilesChanged":false,"domainChanged":false,"formatOk":true,"playModeStopped":true,"suggestedScenarios":[],"files":[],"stopReason":"issue-4.md 시그니처의 4.Domain 새 파일 IAttendanceRepository.cs(void Save(Attendance), Attendance Load())를 Green이 만들지 않았다. 4단계는 4.Domain을 고치지 않으므로 PlayerPrefsAttendanceRepository, AttendanceManager._repository·Save(), SaveManager.SaveAll() 연결을 할 수 없어 Play에 들어가지 않고 멈췄다."}
```

- 남은 변경 (커밋하지 않음):

```
 M Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs
 M Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs
?? Docs/features/attendance/issue-4.md
```

### 해결 (2026-12-08)

- `/tdd-loop 4`로 4단계부터 이어 했다. 화면 연결에서 시그니처대로 `IAttendanceRepository`(4.Domain), `PlayerPrefsAttendanceRepository`(5.Repository)를 만들고, `AttendanceManager`의 불러오기·`Save()`와 `SaveManager.SaveAll()`(재화 → 출석 → 업그레이드, `OnAttendanceChanged`에 바로 저장)을 연결했다. 씬·프리팹 변경은 없다.
- 「Play로 확인」 8개 조건은 사람이 Play에서 확인했다.
- 완료 조건 검증(`ac-verifier`): EditMode 5개, Play 8개 모두 충족. ⚠️(SaveManager의 null 확인 없는 구독은 기존 방식과 같음, 이 STOP 절)는 고치지 않기로 했다. Refactor: 고칠 것 없음.
