# 이슈 5. 수령 가능·수령 연출

- 기준: [`issues.md`](issues.md) 이슈 5, [`prd.md`](prd.md) ADR-6(파일 구성), ADR-8(`Confetti`의 "방금 받음" 상태), [`spec-fixed.md`](spec-fixed.md) 연출 오브젝트 표(149~158줄)
- 상태: 시그니처 승인 / 시나리오 승인 (자율 루프)

## 시그니처

이번 이슈는 1.UI만 바꾼다. `4.Domain`의 새 파일·새 멤버는 없다.

### `UI_AttendanceSlot` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs`
- 종류: UI
- 따르는 패턴: 이슈 2·3의 `Show`

```csharp
public class UI_AttendanceSlot : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI _amountText;
    [SerializeField] private Image _coinImage;
    [SerializeField] private GameObject _check;
    [SerializeField] private GameObject _checkIcon;
    [SerializeField] private GameObject _doneCover;
    [SerializeField] private GameObject _highlight;
    [SerializeField] private GameObject _readyBg;
    [SerializeField] private GameObject _sparkle;

    public void Show(AttendanceReward reward, Sprite icon, bool isClaimed, bool isReady);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `Show(reward, icon, isClaimed, isReady)` | **이번에 바뀜** (`isReady` 매개변수를 더함 — 새로 정한 이름). `reward`가 `null`이면 `ArgumentNullException`(기존). `isReady`(오늘 칸이고 받을 수 있음)이면 `Highlight`·`ReadyBg`(노란 배경)·`Sparkle`을 켠다. `isClaimed`이면 `Check`·`DoneCover`(어두운 덮개)·`CheckIcon`을 켜고 재화 아이콘을 반투명하게 한다. 둘 다 아니면 모두 끈다(2026-12-08 사람 결정으로 바뀜). `_readyBg`가 비어 있으면(7일차 칸) 건너뛴다 |

### `UI_AttendancePopup` (이번에 바뀜)

- 파일: `Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs`
- 종류: UI
- 따르는 패턴: ADR-8

```csharp
public class UI_AttendancePopup : MonoBehaviour
{
    // 필드는 이슈 1~3 그대로(_readyGlow, _fxGlow, _fxRays, _fxSparkle, _confetti 포함)
    private bool _justClaimed;   // 새로 만듦 (ADR-8)

    private void OnEnable();
    private void OnDisable();            // 이번에 바뀜: _justClaimed를 끈다
    private void OnClaimButtonClicked(); // 이번에 바뀜: Execute()가 true면 _justClaimed를 켠다
    private void Refresh();              // 이번에 바뀜: 칸에 isReady를 넘기고 연출 오브젝트를 켜고 끈다
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| `_justClaimed` | 없음. 저장하지 않는 화면 상태(ADR-8) |
| `OnDisable()` | 없음. `_justClaimed`를 `false`로 둔다 |
| `OnClaimButtonClicked()` | 없음. `Execute()`가 `false`면 `_justClaimed`를 바꾸지 않는다 |
| `Refresh()` | 없음. 받을 수 있으면 `ReadyGlow`·`FxGlow`·`FxRays`·`FxSparkle`을 켜고, 오늘 칸(1번 칸부터 셀 때 `claimedCount`번째 인덱스)에만 `isReady = true`를 넘긴다. `Confetti`는 `_justClaimed`일 때만 켠다 |

### 판단이 갈린 곳

- 오늘 칸의 `Highlight`: `spec-fixed.md` 149줄과 이슈 설명대로 켠다. Play 조건 1의 "다른 칸의 강조 오브젝트는 꺼져 있다"는 오늘 칸이 아닌 칸의 받을 수 있음 연출(`Sparkle` 등)을 말하는 것으로 읽는다. 2026-12-08 사람이 목업으로 정함: 노란 배경(`ReadyBg`)은 받을 수 있는 오늘 칸에 쓰고, 받은 칸은 흰 배경에 `DoneCover`와 체크로 보인다. 받은 뒤 안내 문구는 "오늘 보상을 받았어요. 내일 또 오세요!"다. `ReadyGlow`는 `Slot7/Highlight` 아래에서 `Slot7` 바로 아래로 옮겼다(사람 결정).

### 이 이슈에서 다루지 않는 것

- 애니메이션(켜고 끄기만 한다)
- HUD 알림 점과 앱 복귀 갱신: 이슈 6

## 테스트 시나리오 (EditMode)

- 없음. `issues.md`: "화면 오브젝트를 켜고 끄는 일이라 Play로 확인한다."
- 이번 이슈는 `4.Domain`과 명세 코드를 바꾸지 않으므로 Red의 stub 대상도 없다.

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| 없음 | 없음 |

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given 오늘 받을 수 있을 때
  When 출석 창을 열면
  Then 오늘 칸의 `Highlight`·`ReadyBg`(노란 배경)·`Sparkle`과 `ReadyGlow`·`FxGlow`·`FxRays`·`FxSparkle`이 보이고, `Confetti`는 보이지 않는다. 다른 칸의 강조 오브젝트는 꺼져 있다. 받으면 그 칸은 노란 배경이 꺼져 흰 배경이 되고, `DoneCover`(어두운 덮개)와 체크가 보인다. (2026-12-08 사람 결정: 받은 칸 노란 강조 → 오늘 칸 노란 강조로 바꿈)
- [x] Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 누르면
  Then 반짝임 오브젝트가 모두 꺼지고 `Confetti`가 보인다.
- [x] Given 방금 받아 `Confetti`가 보일 때
  When 창을 닫았다 다시 열면
  Then `Confetti`는 보이지 않는다.
- [x] Given 7일차 칸(`ReadyBg`가 없는 칸)이 오늘 칸일 때
  When 출석 창을 열면
  Then 오류 없이 `Highlight`와 `Sparkle`이 보인다.

## 자율 루프 STOP

- 날짜: 2026-12-08
- 단계: Play (화면 연결과 Play 확인)
- 이유: Play 조건 1 FAIL. 제공 프리팹 `UI_AttendancePopup`에서 `ReadyGlow`가 `Window/Slot7/Highlight/ReadyGlow`에 있고 `FxGlow`·`FxRays`·`FxSparkle`도 `Window/Slot7` 아래에 있다. 오늘 칸이 7일차가 아니면 `Slot7/Highlight`가 꺼져 있으므로 `ReadyGlow`를 켜도 보이지 않는다(activeSelf=True, activeInHierarchy=False). 고치려면 `Slot7/Highlight`를 켜거나(「다른 칸의 강조 오브젝트는 꺼져 있다」와 어긋남) 프리팹 계층에서 `ReadyGlow`를 옮겨야(제공 프리팹 구조 변경) 하는데 문서에 정해져 있지 않다. 조건 2~4는 PASS이지만 `runtime_simulate_pointer` 클릭이 먹지 않아 `ExecuteEvents`로 클릭을 보냈다.
- 마지막 결과 JSON:

```json
{"stage":"play","status":"STOP","wired":[{"what":"UI_AttendanceSlot.Show에 isReady 매개변수: 받을 수 있는 오늘 칸은 Highlight·Sparkle 켜고 ReadyBg 끔","where":"Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs:18"},{"what":"UI_AttendancePopup._justClaimed 필드(ADR-8), OnDisable에서 false","where":"Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs:34"},{"what":"OnClaimButtonClicked: Execute()가 true면 _justClaimed 켜고 Refresh","where":"Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs:84"},{"what":"Refresh: isReady = canClaim && i == claimedCount, ReadyGlow·FxGlow·FxRays·FxSparkle은 canClaim, Confetti는 _justClaimed","where":"Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs:102"}],"sceneChanges":[],"play":[{"condition":"조건 1 (받을 수 있을 때 창을 열면 오늘 칸 Sparkle, ReadyGlow·Fx* 보임, Confetti 안 보임)","result":"FAIL","fixes":0,"evidence":"Slot1 Highlight·Sparkle 켜짐, Fx* 켜짐, Confetti 꺼짐. 그러나 ReadyGlow는 Slot7/Highlight 아래라 activeInHierarchy=False"},{"condition":"조건 2 (수령하면 반짝임 꺼지고 Confetti 보임)","result":"PASS","fixes":0},{"condition":"조건 3 (닫았다 다시 열면 Confetti 안 보임)","result":"PASS","fixes":0},{"condition":"조건 4 (7일차가 오늘 칸이면 오류 없이 Highlight·Sparkle)","result":"PASS","fixes":0}],"consoleErrors":[],"tests":{"passed":82,"failed":0},"testFilesChanged":false,"domainChanged":false,"formatOk":true,"playModeStopped":true,"suggestedScenarios":[],"files":["Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs","Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs"],"stopReason":"ReadyGlow가 Slot7/Highlight 아래에 있어 7일차가 아닌 날에는 보일 수 없다. Slot7/Highlight를 켤지 프리팹에서 ReadyGlow를 옮길지 문서에 없다."}
```

- 남은 변경 (커밋하지 않음):

```
 M Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs
 M Assets/01.Scripts/UI/Attendance/UI_AttendanceSlot.cs
?? Docs/features/attendance/issue-5.md
```

- 해결 (2026-12-08, `/tdd-loop 5`): 사람이 `ReadyGlow`를 `Slot7/Highlight` 아래에서 `Slot7` 바로 아래로 옮기기로 정해 프리팹에서 옮겼다. 같은 날 사람이 목업으로 칸 표시를 다시 정했다(오늘 칸 = 노란 배경·강조·반짝임, 받은 칸 = 흰 배경·어두운 덮개·체크, 받은 뒤 문구 "오늘 보상을 받았어요. 내일 또 오세요!"). Play 조건 4개는 사람이 Play에서 모두 확인했다. 완료 조건 검증의 ⚠️ 3개(Fx 오브젝트가 `Slot7` 아래에 남음, 7일차 수령 직후 Play, 빠른 두 번 누름 Play)는 사람이 하지 않기로 했다.
