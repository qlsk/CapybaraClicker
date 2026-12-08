# 이슈 3. 7칸 한 바퀴와 다시 시작

- 기준: [`issues.md`](issues.md) 이슈 3, [`prd.md`](prd.md) ADR-1(칸 수 계산), [`spec-fixed.md`](spec-fixed.md) 출석 규칙 5~7
- 상태: 시그니처 승인 / 시나리오 승인 (자율 루프)

## 시그니처

### `Attendance` (이번에 바뀜)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs`
- 종류: 엔티티
- 따르는 패턴: `Upgrade`
- 선언은 이슈 2와 같다. 멤버 이름과 모양은 바뀌지 않고, `GetClaimedCountOn`과 `TryClaim`의 동작이 바뀐다.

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
| 생성자 | 없음. 출석 규칙 10 검사는 이슈 4 |
| `ClaimedCount`, `LastClaimDate` | 없음. `ClaimedCount`는 수령할 때만 바뀐다(출석 규칙 7) |
| `GetClaimedCountOn(today)` | 없음. **이번에 바뀜**: `ClaimedCount`가 `DaysPerCycle`(7)이고 `today`가 `LastClaimDate`와 다른 날이면 0, 그 밖에는 `ClaimedCount` (출석 규칙 5). 상태를 바꾸지 않는다 |
| `CanClaim(today)` | 없음. 이슈 2 그대로(출석 규칙 3) |
| `GetClaimDay(today)` | 오늘 받을 수 없으면 `InvalidOperationException`(이슈 2 그대로). 받을 수 있으면 `GetClaimedCountOn(today) + 1`이므로 리셋 뒤에는 1 |
| `TryClaim(today)` | 오늘 받을 수 없으면 `false`를 돌려주고 상태를 바꾸지 않는다(이슈 2 그대로). **이번에 바뀜**: 받을 수 있으면 `ClaimedCount`를 `GetClaimedCountOn(today) + 1`로, `LastClaimDate`를 `today`로 바꾼 뒤 `true` (출석 규칙 6, 7) |

- 새로 정한 이름: 없음

### `IReadOnlyAttendance` (기존)

- 파일: `Assets/01.Scripts/OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs`
- 바뀌는 것 없음. 참고만 한다.

### 이 이슈에서 다루지 않는 것

- 생성자의 출석 규칙 10 검사, `IAttendanceRepository`, 저장: 이슈 4
- 받을 수 있음 연출과 `Confetti`: 이슈 5
- `RedDot`, `OnTodayRefreshed`: 이슈 6
- UI 코드 변경: 리셋 동작을 위해서는 없음. 이슈 2의 화면이 `GetClaimedCountOn`을 쓰므로 그대로 리셋이 보인다. 다만 Play 확인에서 칸 강조가 문서와 어긋난 것이 드러나, `UI_AttendanceSlot`·`UI_AttendancePopup`을 문서대로(받은 칸만 노란 강조+체크, 오늘 칸은 흰색) 고쳤다(아래 「자율 루프 STOP」의 해결)
- 시각이 붙은 `DateTime`: 이슈 2의 「사람 결정」(선택 A)대로 `Attendance`는 시각 없는 날짜만 받는다고 전제하고 시나리오로 만들지 않는다

## 테스트 시나리오 (EditMode)

- 테스트 파일: `Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs` (이슈 2 테스트에 더함)
- 대상: `4.Domain`의 `Attendance`. UI는 바뀌지 않고 매니저·유스케이스는 시나리오로 만들지 않는다.
- `(이미 동작)`: 이슈 2의 `Attendance.cs`가 이미 그 동작을 해서 처음부터 통과할 것으로 보이는 시나리오다.

### `Attendance`

- [x] [정상] Attendance.GetClaimedCountOn — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 다음 날 2026-12-09에 물으면 0이다
- [x] [정상] Attendance.GetClaimDay — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 다음 날 2026-12-09에 물으면 1이다
- [x] [정상] Attendance.TryClaim — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)으로 다음 날 2026-12-09에 수령하면 true이고 ClaimedCount는 1, LastClaimDate는 2026-12-09다
- [x] [정상] Attendance.CanClaim — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 다음 날 2026-12-09에 물으면 true다 (이미 동작)
- [x] [정상] Attendance.ClaimedCount — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 2026-12-09에 GetClaimedCountOn과 GetClaimDay를 물은 뒤에도 7이다 (이미 동작)
- [x] [경계] Attendance.GetClaimedCountOn — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 같은 날 2026-12-08에 물으면 7이다 (이미 동작)
- [x] [경계] Attendance.CanClaim — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 같은 날 2026-12-08에 물으면 false다 (이미 동작)
- [x] [경계] Attendance.GetClaimedCountOn — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 과거 날짜 2026-12-01에 물으면 0이다
- [x] [경계] Attendance.GetClaimDay — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 과거 날짜 2026-12-01에 물으면 1이다
- [x] [경계] Attendance.GetClaimedCountOn — 2026-12-08에 6일차를 받은 기록(6칸, 2026-12-08)에서 다음 날 2026-12-09에 물으면 6이다 (리셋은 7칸일 때만) (이미 동작)
- [x] [경계] Attendance.TryClaim — 2026-12-08에 6일차를 받은 기록(6칸, 2026-12-08)으로 다음 날 2026-12-09에 수령하면 true이고 ClaimedCount는 7, LastClaimDate는 2026-12-09다 (이미 동작)
- [x] [경계] Attendance.GetClaimDay — 0칸·날짜 없음, 1~7칸·2026-12-08인 기록 8개 각각에서 받을 수 있는 날 2026-12-09와 2026-12-01에 물으면 언제나 1~7 안에 있다
- [x] [예외] Attendance.GetClaimDay — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)에서 같은 날 2026-12-08에 물으면 InvalidOperationException을 던진다 (이미 동작)
- [x] [예외] Attendance.TryClaim — 2026-12-08에 7일차를 받은 기록(7칸, 2026-12-08)으로 같은 날 2026-12-08에 수령하면 false이고 ClaimedCount는 7, LastClaimDate는 2026-12-08 그대로다 (이미 동작)

## 완료 조건 대조

| EditMode 완료 조건 (issues.md) | 시나리오 |
| --- | --- |
| Given 2026-12-08에 7일차를 받은 기록일 때 When 같은 날 2026-12-08에 물으면 Then 받을 수 없고, 오늘 기준 받은 칸 수는 7이다. | [경계] Attendance.CanClaim — 같은 날 false / [경계] Attendance.GetClaimedCountOn — 같은 날 7 |
| Given 2026-12-08에 7일차를 받은 기록일 때 When 다음 날 2026-12-09에 물으면 Then 오늘 기준 받은 칸 수는 0, 오늘 칸은 1일차이고, 저장된 받은 칸 수는 7 그대로다. | [정상] Attendance.GetClaimedCountOn — 2026-12-09에 0 / [정상] Attendance.GetClaimDay — 2026-12-09에 1 / [정상] Attendance.ClaimedCount — 물은 뒤에도 7 |
| Given 2026-12-08에 7일차를 받은 기록일 때 When 2026-12-09에 수령하면 Then 1일차를 받고 저장된 받은 칸 수는 1, 마지막 수령 날짜는 2026-12-09다. | [정상] Attendance.TryClaim — 2026-12-09에 수령하면 true, ClaimedCount 1, LastClaimDate 2026-12-09 |
| Given 2026-12-08에 7일차를 받은 기록일 때 When 과거 날짜 2026-12-01에 물으면 Then 오늘 기준 받은 칸 수는 0이다. | [경계] Attendance.GetClaimedCountOn — 과거 날짜 2026-12-01에 0 |
| Given 0~7칸의 올바른 기록과 아무 날짜일 때 When 받을 수 있는 날에 오늘 칸을 물으면 Then 오늘 칸은 언제나 1~7 안에 있다. | [경계] Attendance.GetClaimDay — 기록 8개 각각에서 2026-12-09와 2026-12-01에 물으면 1~7 안 |

모든 EditMode 완료 조건에 시나리오가 있다. "확인 못 함"인 조건은 없다. 완료 조건에 없는 시나리오(리셋 뒤 `CanClaim`, 과거 날짜 `GetClaimDay`, 6칸 다음 날 리셋 없음, 6칸에서 7칸 수령, 같은 날 `GetClaimDay` 예외와 `TryClaim` 실패)는 경계·예외로 더했다.

## Play로 확인 (시나리오로 만들지 않음)

- [x] Given 1~7일차를 날짜를 하루씩 바꿔 가며 받아 7일차까지 받았을 때
  When 같은 날 창을 다시 열면
  Then 7칸 모두 체크로 보이고 `ClaimButton`은 꺼져 있다.
- [x] Given 7일차를 받은 뒤 기기 날짜를 다음 날로 바꾸고 Play를 다시 시작하지 않은 채
  When 창을 닫았다 다시 열면
  Then 노란 강조와 체크가 모두 지워지고, 받으면 1일차 보상(골드 100)을 받는다.

## 자율 루프 STOP

- 날짜: 2026-12-08
- 단계: Play (화면 연결과 Play 확인)
- 이유: Play 조건 2 FAIL — 날짜가 바뀐 뒤 다시 연 창에서 체크는 지워지고 1일차 골드 100도 받지만, 1일차(오늘) 칸에 Highlight·ReadyBg(노란 배경)가 켜져 「노란 강조가 모두 지워지고」와 맞지 않는다. 문서(spec-fixed.md 132·149·152줄, issues.md 89줄, prd.md 51줄)는 "받은 칸 = 노란 강조+체크, 오늘 칸 = 흰색"인데, 이슈 2 커밋 616c159의 UI는 "오늘 칸 = 노란 배경, 받은 칸 = 어두운 배경"으로 그린다. 어느 쪽이 맞는지 사람이 정해야 한다. Domain 리셋 동작은 Play에서 맞게 동작했다.
- 마지막 결과 JSON:

```json
{"stage":"play","status":"STOP","wired":[],"sceneChanges":[],"play":[{"condition":"Given 1~7일차를 날짜를 하루씩 바꿔 가며 받아 7일차까지 받았을 때 When 같은 날 창을 다시 열면 Then 7칸 모두 체크로 보이고 `ClaimButton`은 꺼져 있다.","result":"PASS","fixes":0,"evidence":"slot1~7 모두 _check·_checkIcon 켜짐, _highlight·_readyBg 꺼짐, claimButton.interactable=False, 문구 '내일 다시 와 주세요.', 콘솔 오류 0"},{"condition":"Given 7일차를 받은 뒤 기기 날짜를 다음 날로 바꾸고 Play를 다시 시작하지 않은 채 When 창을 닫았다 다시 열면 Then 노란 강조와 체크가 모두 지워지고, 받으면 1일차 보상(골드 100)을 받는다.","result":"FAIL","fixes":0,"evidence":"체크 모두 지워짐, GetClaimedCountOn(today)=0, 받으면 1일차 골드 +100, ClaimedCount=1, LastClaimDate=2026-12-08. 그러나 1일차 칸의 _highlight·_readyBg가 켜져 노란 배경으로 보임(UI_AttendancePopup.Refresh의 isReady, UI_AttendanceSlot.Show). 콘솔 오류 0"}],"consoleErrors":[],"tests":{"passed":72,"failed":0},"testFilesChanged":false,"domainChanged":false,"formatOk":true,"playModeStopped":true,"suggestedScenarios":[],"files":[],"stopReason":"문서(받은 칸 노란 강조, 오늘 칸 흰색)와 커밋된 이슈 2 UI(오늘 칸 노란 배경, 받은 칸 어두운 배경)가 서로 달라 어느 쪽으로 고칠지 정할 수 없음"}
```

- 남은 변경 (커밋하지 않음):

```
 M Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs
 M Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs
?? Docs/features/attendance/issue-3.md
```

### 해결 (2026-12-08)

- 사람 결정: 문서대로 UI를 고친다. `UI_AttendanceSlot.Show`에서 `isReady`를 빼고, 받은 칸만 `Highlight`·`ReadyBg`·`Check`·`CheckIcon`을 켠다. 받지 않은 칸(오늘 칸 포함)은 모두 끈다. 받은 칸의 아이콘 반투명·배경 어둡게는 문서에 없어 뺐다.
- 「Play로 확인」 두 조건은 사람이 Play에서 확인했다(`/tdd-loop 3`).
- 완료 조건 검증(`ac-verifier`): EditMode 5개, Play 2개 모두 충족. Refactor: 고칠 것 없음.
