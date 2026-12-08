# 이슈 7. 보상 표 검사와 수령 막기

- 기준: [`issues.md`](issues.md) 이슈 7, [`prd.md`](prd.md) ADR-9(보상 표 검사 위치와 실패 시 동작), ADR-6(파일 구성)
- 상태: 시그니처 승인 / 시나리오 승인

## 시그니처

이번 이슈는 3.Manager, 2.UseCase, 1.UI만 바꾼다. `4.Domain`의 새 파일·새 멤버는 없다.

### `AttendanceManager` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/3.Manager/AttendanceManager.cs`
- 종류: 매니저
- 따르는 패턴: `UpgradeManager.OnAwake`의 테이블 검사 자리

```csharp
public class AttendanceManager : SingletonBehaviour<AttendanceManager>
{
    // 이슈 1~6의 멤버는 그대로
    public bool IsRewardTableValid { get; private set; }   // 새로 만듦 (ADR-6·9)
    public int RewardCount { get; }                        // 새로 만듦 (새로 정한 이름): 보상 표의 칸 수
    protected override void OnAwake();                     // 이번에 바뀜: 보상 표 검사
    public bool TryClaim();                                // 이번에 바뀜: 표가 잘못되면 false
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `OnAwake()` | 보상 표가 없으면 `InvalidOperationException`(기존). 칸 수가 `Attendance.DaysPerCycle`과 다르거나 금액이 0 이하인 칸이 있으면 틀린 것마다 `Debug.LogError`(칸 수, 일차와 금액)를 남기고 `IsRewardTableValid`를 `false`로 둔다. 예외는 던지지 않는다 |
| `TryClaim()` | `IsRewardTableValid`가 `false`면 기록을 바꾸지 않고 이벤트도 내지 않고 `false` |
| `IsRewardTableValid` | 없음 |
| `RewardCount` | 없음 |

### `ClaimAttendanceUseCase` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs`
- 종류: 유스케이스

```csharp
public class ClaimAttendanceUseCase
{
    public bool CanExecute();   // 이번에 바뀜: IsRewardTableValid도 묻는다
    public bool Execute();      // 기존
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `CanExecute()` | `IsRewardTableValid`가 `false`면 `false`. 그래서 `ClaimButton`과 `RedDot`이 꺼진다 |

### `UI_AttendanceSlot` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs`
- 종류: UI

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed, bool isReady); // 이번에 바뀜: Coin을 켠다
    public void ShowEmpty();                                                              // 새로 만듦 (새로 정한 이름)
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Show(...)` | 기존 그대로(`reward`가 `null`이면 `ArgumentNullException`). 바뀐 것은 `Coin`을 켜는 것뿐 |
| `ShowEmpty()` | 없음. `Amount`를 비우고 `Coin`을 끄고, `Highlight`·`ReadyBg`·`Sparkle`·`Check`·`DoneCover`·`CheckIcon`을 끈다 |

### `UI_AttendancePopup` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs`
- 종류: UI

```csharp
private const string InvalidTableMessage = "출석 보상을 불러오지 못했습니다.";   // 새로 만듦
private void Refresh();   // 이번에 바뀜
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Refresh()` | 없음. `i < RewardCount`인 칸은 `Show`, 그 밖의 칸은 `ShowEmpty()`. `IsRewardTableValid`가 `false`면 `MessageText`에 `InvalidTableMessage` |

### 판단이 갈린 곳

- `RewardCount`: 6칸 표에서 `GetReward(7)`은 예외를 던지므로 출석 창이 칸 수를 알아야 한다. `GetReward`가 `null`을 돌려주게 바꾸면 이슈 1의 동작이 바뀌고, `TryGetReward(out …)`는 CLAUDE.md가 막으므로 칸 수를 연다.
- `ShowEmpty()`: `Show`가 `null`을 받게 하면 이슈 2의 `ArgumentNullException`이 깨지므로 따로 둔다.
- 금액이 0인 칸은 칸 자체는 있으므로 "+0 골드"로 보인다. ADR-9가 비우라고 한 것은 보상이 없는 칸뿐이다. 수령은 어차피 막힌다.
- 보상이 없는 칸은 받은 표시도 끈다.

### 이 이슈에서 다루지 않는 것

- `OnValidate`로 에디터에서 검사(ADR-9 Alternatives에서 고르지 않음)

## 테스트 시나리오 (EditMode)

- 없음. `issues.md`: "검사는 매니저 `OnAwake`에 있으므로 Play로 확인한다. 이슈 1~3의 EditMode 테스트가 계속 통과해야 한다."
- 이번 이슈는 `4.Domain`과 명세 코드를 바꾸지 않으므로 Red의 stub 대상도 없다.

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given 보상 표에 6칸만 있을 때
  When Play를 시작하면
  Then Console에 칸 수가 틀렸다는 오류 로그가 보인다.
- [x] Given 보상 표에 6칸만 있을 때
  When 출석 창을 열면
  Then "출석 보상을 불러오지 못했습니다."가 보이고, `ClaimButton`이 꺼져 있으며, 7일차 칸의 금액과 아이콘이 비어 있다. HUD의 `RedDot`은 꺼져 있다.
- [x] Given 보상 표의 2일차 금액이 0일 때
  When Play를 시작해 출석 창을 열면
  Then Console에 금액이 틀렸다는 오류 로그가 보이고, 수령이 막혀 있다.
- [x] Given 보상 표가 잘못돼 수령이 막혀 있을 때
  When 카피바라를 누르고 업그레이드를 사면
  Then 골드와 업그레이드는 평소대로 동작한다.
- [x] Given 보상 표가 잘못된 동안 출석 창을 열었다 닫은 계정일 때
  When 보상 표를 올바르게 고치고 다시 Play하면
  Then 출석 기록은 그대로이고, 이어서 다음 칸을 받을 수 있다.
