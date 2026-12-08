# 이슈 1. 출석 창 열고 닫기와 7칸 보상 표시

- 기준: [`issues.md`](issues.md) 이슈 1, [`prd.md`](prd.md) ADR-6(파일 구성), ADR-9(보상 표 미연결)
- 상태: 시그니처 승인 / 시나리오 승인

## 시그니처

### `AttendanceReward` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/AttendanceReward.cs`
- 종류: 기획 값 (`[Serializable]`)
- 따르는 패턴: `UpgradeSpec`

```csharp
[Serializable]
public class AttendanceReward
{
    [SerializeField] private CurrencyType _type = CurrencyType.Gold;
    [SerializeField] private double _amount = 100;

    public AttendanceReward();
    public AttendanceReward(CurrencyType type, double amount);

    public CurrencyType Type { get; }      // => _type
    public double Amount { get; }          // => _amount
    public Currency ToCurrency();
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 두 개 | 없음. 값을 검사하지 않는다 (인스펙터 값도 생성자를 거치지 않으므로 검사는 `ToCurrency`와 이슈 7에서 한다) |
| `Type`, `Amount` | 없음 |
| `ToCurrency()` | `Amount`가 음수, NaN, 무한대이면 `ArgumentOutOfRangeException` (`Currency` 생성자가 던짐). `Type`이 정의되지 않은 값(`Count` 등)이어도 `ArgumentOutOfRangeException` |

- 새로 정한 것: 값을 받는 생성자(`UpgradeSpec`에는 없음. 테스트에서 "젬 100" 보상을 만들기 위해 두고, Unity 직렬화용 빈 생성자도 남긴다), `ToCurrency()`라는 이름

### `AttendanceRewardTableSO` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/AttendanceRewardTableSO.cs`
- 종류: ScriptableObject
- 따르는 패턴: `UpgradeSpecTableSO`

```csharp
[CreateAssetMenu(fileName = "AttendanceRewardTable", menuName = "CapybaraClicker/Attendance Reward Table")]
public class AttendanceRewardTableSO : ScriptableObject
{
    [SerializeField] private List<AttendanceReward> _rewards = new List<AttendanceReward>();

    public IReadOnlyList<AttendanceReward> Rewards { get; }   // => _rewards
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Rewards` | 없음. 칸 수 검사는 이슈 7(ADR-9)에서 한다 |

### `AttendanceManager` (새로 만듦)

- 파일: `Assets/01.Scripts/OutGame/Attendance/3.Manager/AttendanceManager.cs`
- 종류: 매니저 (`SingletonBehaviour<AttendanceManager>`)
- 따르는 패턴: `UpgradeManager`

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    [SerializeField] private AttendanceRewardTableSO _rewardTable;

    protected override void OnAwake();
    public AttendanceReward GetReward(int day);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnAwake()` | `_rewardTable`이 연결되지 않았으면 `InvalidOperationException` (ADR-9, `UpgradeManager`와 같은 문구 형식) |
| `GetReward(day)` | `day`가 1보다 작거나 보상 표의 칸 수보다 크면 `ArgumentOutOfRangeException`. `day`는 1부터 센다(1일차 = 1) |

- 새로 정한 것: `GetReward`는 1부터 세고, 범위는 보상 표의 칸 수로 검사한다(`DaysPerCycle`은 이슈 2에서 생긴다)

### `UI_AttendanceButton` (새로 만듦)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceButton.cs`
- 종류: UI (HUD의 `AttendanceButton`에 붙임)
- 따르는 패턴: `UI_UpgradeItem` (`Start`에서 `onClick.AddListener`)

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;
    [SerializeField] private GameObject _popup;   // 꺼져 있는 UI_AttendancePopup 오브젝트

    private void Start();
    private void OnButtonClicked();               // _popup을 켠다
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 전부 | 없음. 참조가 비어 있는지는 Play로 확인한다 |

### `UI_AttendancePopup` (새로 만듦)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs`
- 종류: UI (`UI_AttendancePopup` 프리팹 루트에 붙임)

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    [SerializeField] private UI_AttendanceSlot[] _slots;   // Slot1~Slot7 순서
    [SerializeField] private Button _closeButton;
    [SerializeField] private Button _claimButton;
    [SerializeField] private Sprite _goldIcon;             // UI_ic_gold
    [SerializeField] private Sprite _gemIcon;              // UI_ic_gem
    [SerializeField] private GameObject _readyGlow;
    [SerializeField] private GameObject _fxGlow;
    [SerializeField] private GameObject _fxRays;
    [SerializeField] private GameObject _fxSparkle;
    [SerializeField] private GameObject _confetti;

    private void Awake();               // CloseButton 연결
    private void OnEnable();            // 칸 채우기, ClaimButton 끄기, 연출 끄기
    private void OnCloseButtonClicked();
    private Sprite GetIcon(CurrencyType type);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `GetIcon(type)` | 골드·젬이 아닌 종류면 `ArgumentOutOfRangeException` |
| 나머지 | 없음. 참조가 비어 있는지는 Play로 확인한다 |

- 새로 정한 것: 골드·젬 스프라이트를 출석 창이 들고 칸에 넘긴다(정의서 「칸 채우기」). `ClaimButton`은 `interactable = false`로만 두고 누를 때의 처리는 연결하지 않는다

### `UI_AttendanceSlot` (새로 만듦)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs`
- 종류: UI (`Slot1`~`Slot7`에 붙임)
- 따르는 패턴: `UI_UpgradeItem`

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _checkIcon;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;     // 7칸 중 하나는 없어 비워 둔다
    [SerializeField] private GameObject _sparkle;

    public void Show(AttendanceReward reward, Sprite icon);   // 금액·아이콘을 넣고 상태 오브젝트를 모두 끈다
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Show(reward, icon)` | `reward`가 `null`이면 `ArgumentNullException`. `_readyBg`가 비어 있으면 건너뛴다 |

### 이 이슈에서 다루지 않는 것

- `Attendance`, `IReadOnlyAttendance`, `IDateProvider`, `DeviceDateProvider`, `Today`, `TryClaim`, `OnAttendanceChanged`, `ClaimAttendanceUseCase`: 이슈 2
- 칸의 체크·덮개·강조 표시: 이슈 2. 이번 이슈의 `Show`는 모두 끈다
- `RedDot`, `OnTodayRefreshed`: 이슈 6
- 보상 표의 칸 수·금액 검사, `IsRewardTableValid`, 보상이 없는 칸 비우기: 이슈 7. 그 전까지 `GetReward`는 범위 밖이면 예외를 던진다

## 테스트 시나리오 (EditMode)

- 테스트 파일: `Assets/01.Scripts/Tests/Editor/Attendance/AttendanceRewardTests.cs`
- 대상: `4.Domain`의 `AttendanceReward`, `AttendanceRewardTableSO`. `AttendanceManager`와 UI 스크립트의 실패하는 경우(`OnAwake`, `GetReward`, `GetIcon`, `Show`)는 매니저·UI라 시나리오로 만들지 않는다. `OnAwake`는 아래 「Play로 확인」에서 확인한다.

### `AttendanceReward`

- [x] [정상] AttendanceReward 생성자 — 젬, 100으로 만들면 `Type`은 `CurrencyType.Gem`, `Amount`는 100이다
- [x] [정상] AttendanceReward.ToCurrency — 젬 100인 보상이면 종류가 젬이고 금액이 100인 `Currency`를 돌려준다
- [x] [정상] AttendanceReward.ToCurrency — 골드 100인 보상이면 종류가 골드이고 금액이 100인 `Currency`를 돌려준다
- [x] [경계] AttendanceReward 빈 생성자 — 인자 없이 만들면 `Type`은 `CurrencyType.Gold`, `Amount`는 100이다
- [x] [경계] AttendanceReward.ToCurrency — 골드 0인 보상이면 예외 없이 금액이 0인 골드 `Currency`를 돌려준다
- [x] [경계] AttendanceReward 생성자 — 금액 -1로 만들면 예외 없이 만들어지고 `Amount`는 -1이다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 -1이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 `double.NaN`이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 금액이 `double.PositiveInfinity`이면 `ArgumentOutOfRangeException`을 던진다
- [x] [예외] AttendanceReward.ToCurrency — 종류가 `CurrencyType.Count`이면 `ArgumentOutOfRangeException`을 던진다

### `AttendanceRewardTableSO`

- [x] [경계] AttendanceRewardTableSO.Rewards — `ScriptableObject.CreateInstance`로 새로 만든 표는 칸이 0개다

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| Given 재화 종류가 젬이고 금액이 100인 출석 보상이 있을 때 When `Currency` 값으로 바꾸면 Then 종류가 젬이고 금액이 100인 `Currency`가 나온다. | [정상] AttendanceReward.ToCurrency — 젬 100인 보상이면 종류가 젬이고 금액이 100인 `Currency`를 돌려준다 |

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given GameScene에 들어왔을 때
  When 아무것도 누르지 않으면
  Then 출석 창이 열려 있지 않다.
- [x] Given 출석 창이 닫혀 있을 때
  When HUD의 `AttendanceButton`을 누르면
  Then 출석 창이 열리고 7칸에 "+100 골드 / +100 골드 / +5 젬 / +100 골드 / +100 골드 / +5 젬 / +100 젬"이 보이며, 1·2·4·5일차는 골드 아이콘, 3·6·7일차는 젬 아이콘이다.
- [x] Given 출석 창이 열려 있을 때
  When `CloseButton`을 누르면
  Then 출석 창이 닫힌다.
- [x] Given `AttendanceRewardTable.asset`의 3일차를 골드 300으로 바꿨을 때
  When 출석 창을 열면
  Then 3일차 칸에 300과 골드 아이콘이 보인다.
- [x] Given `AttendanceManager`에 보상 표를 연결하지 않았을 때
  When Play를 시작하면
  Then Console에 `InvalidOperationException`이 보인다.
