# 이슈 6. HUD 알림 점과 앱 복귀 갱신

- 기준: [`issues.md`](issues.md) 이슈 6, [`prd.md`](prd.md) ADR-3(`RedDot` 다시 그리기), ADR-6(파일 구성), ADR-7(`SaveManager`는 `OnTodayRefreshed`를 구독하지 않음)
- 상태: 시그니처 승인 / 시나리오 승인

## 시그니처

이번 이슈는 3.Manager와 1.UI만 바꾼다. `4.Domain`의 새 파일·새 멤버는 없다. `HUD.prefab`에서 `RedDot`은 `AttendanceButton` 바로 아래에 있다(확인함).

### `AttendanceManager` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/3.Manager/AttendanceManager.cs`
- 종류: 매니저
- 따르는 패턴: `OnAttendanceChanged`, `SaveManager.OnApplicationPause`

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 이슈 1~5의 멤버는 그대로
    public event Action OnTodayRefreshed;           // 새로 만듦 (ADR-3)
    private void OnApplicationPause(bool paused);   // 새로 만듦
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnTodayRefreshed` | 없음. "오늘 날짜를 다시 확인했으니 다시 그려라"는 뜻이며 저장을 부르지 않는다. `SaveManager`는 구독하지 않는다(ADR-7) |
| `OnApplicationPause(paused)` | 없음. `paused`가 `true`면 아무것도 하지 않고, `false`(포그라운드로 돌아옴)면 `OnTodayRefreshed`를 한 번 낸다 |

### `UI_AttendanceButton` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceButton.cs`
- 종류: UI
- 따르는 패턴: `UI_AttendancePopup`(`OnEnable` 구독·`OnDisable` 해제, `ClaimAttendanceUseCase.CanExecute()`)

```csharp
public class UI_AttendanceButton : MonoBehaviour
{
    [SerializeField] private Button _button;        // 기존
    [SerializeField] private GameObject _popup;     // 기존
    [SerializeField] private GameObject _redDot;    // 새로 만듦 (새로 정한 이름)

    private readonly ClaimAttendanceUseCase _claimUseCase = new ClaimAttendanceUseCase(); // 새로 만듦

    private void Start();            // 기존: 버튼 연결
    private void OnEnable();         // 새로 만듦: OnAttendanceChanged·OnTodayRefreshed 구독 후 Refresh
    private void OnDisable();        // 새로 만듦: 매니저가 있을 때만 해제
    private void OnButtonClicked();  // 이번에 바뀜: Refresh 후 출석 창을 켠다
    private void Refresh();          // 새로 만듦: _redDot을 CanExecute()로 켜고 끈다
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 모든 멤버 | 없음 |

### `UI_AttendancePopup` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs`
- 종류: UI
- 새 멤버 없음. `OnEnable`에서 `OnTodayRefreshed`도 `Refresh`로 구독하고, `OnDisable`에서 매니저가 있을 때만 해제한다.

### 판단이 갈린 곳

- 받은 뒤 창을 열어 둔 채 앱 복귀로 다음 날이 되면 `Confetti`는 창을 닫을 때까지 남는다. ADR-8대로 `_justClaimed`는 창을 닫을 때만 끄므로 이번 이슈에서 바꾸지 않는다.
- `UI_AttendanceButton`은 버튼 연결을 `Start`에 두고 구독만 `OnEnable`/`OnDisable`에 둔다.

### 이 이슈에서 다루지 않는 것

- 포그라운드에서 자정을 넘길 때 실시간 갱신(`Update`·코루틴, ADR-3 Alternatives에서 고르지 않음)
- 보상 표 오류 때 수령 막기(`IsRewardTableValid`): 이슈 7

## 테스트 시나리오 (EditMode)

- 없음. `issues.md`: "이벤트와 화면 갱신은 Play로 확인한다."
- 이번 이슈는 `4.Domain`과 명세 코드를 바꾸지 않으므로 Red의 stub 대상도 없다.

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given 오늘 받을 수 있을 때
  When GameScene에 들어오면
  Then HUD의 `RedDot`이 보인다.
- [x] Given `RedDot`이 보일 때
  When 출석 창에서 「보상 수령」을 누르면
  Then `RedDot`이 꺼진다.
- [x] Given 오늘 이미 받아 `RedDot`이 꺼져 있을 때
  When 기기 날짜를 다음 날로 바꾸고 에디터의 일시 정지 버튼을 눌렀다 풀면
  Then `RedDot`이 켜진다.
- [x] Given 오늘 이미 받은 상태로 출석 창이 열려 있을 때
  When 기기 날짜를 다음 날로 바꾸고 에디터의 일시 정지 버튼을 눌렀다 풀면
  Then 출석 창이 다음 칸을 받을 수 있는 상태로 다시 그려진다.
- [x] Given 앱 복귀로 `OnTodayRefreshed`가 났을 때
  When PlayerPrefs를 확인하면
  Then 출석 기록이 다시 저장되지 않았다.
- [x] Given 오늘 이미 받아 `RedDot`이 꺼져 있을 때
  When 기기 날짜를 다음 날로 바꾸고 `AttendanceButton`을 누르면
  Then `RedDot`이 켜지고 출석 창이 받을 수 있는 상태로 열린다.
