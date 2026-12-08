# 출석체크 이슈 분해

- 기준 문서: [`prd.md`](prd.md), [`spec-fixed.md`](spec-fixed.md)
- 원칙: 수직 슬라이싱. 이슈 하나를 끝내면 데이터 → 도메인 → 매니저 → 화면까지 이어져, Play에서 보여 줄 수 있는 동작이 하나 생긴다.
- 순서: 뒤 이슈는 앞 이슈의 결과를 쓴다. 위에서부터 차례로 진행한다.

## 이슈 목록

| # | 제목 | 보여 줄 수 있는 동작 | 쓰는 앞 이슈 | 관련 |
| --- | --- | --- | --- | --- |
| 1 | 출석 창 열고 닫기와 7칸 보상 표시 | HUD 버튼으로 창을 열어 데이터 에셋의 보상 7칸을 보고 닫는다 | — | US-1, US-7, ADR-6 |
| 2 | 오늘 출석 보상 받기 | 「보상 수령」을 누르면 재화가 늘고 칸에 체크가 찍히며 버튼이 꺼진다 | 1 | US-2, US-3, ADR-1·5·6 |
| 3 | 7칸 한 바퀴와 다시 시작 | 7일차를 받은 다음 날 체크가 지워지고 1일차를 받는다 | 2 | US-4, ADR-1 |
| 4 | 출석 기록 저장 | 받은 뒤 앱을 껐다 켜도 기록이 남고, 계정마다 따로 센다 | 2, 3 | US-6, ADR-2·4·7 |
| 5 | 수령 가능·수령 연출 | 받을 수 있을 때 칸과 창이 반짝이고, 받으면 `Confetti`가 터진다 | 2 | US-2, ADR-8 |
| 6 | HUD 알림 점과 앱 복귀 갱신 | 받을 수 있으면 `RedDot`이 켜지고, 자정 뒤 앱으로 돌아오면 갱신된다 | 1, 2 | US-5, ADR-3 |
| 7 | 보상 표 검사와 수령 막기 | 보상 표가 잘못되면 안내 문구가 보이고 수령이 막힌다 | 1, 2, 6 | US-7, ADR-9 |

## 모든 이슈에 공통인 완료 조건

- `dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/`가 통과한다.
- Unity Console에 컴파일 오류가 없다.
- `4.Domain`을 고친 이슈는 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 클래스 위 한 줄, 메서드 안 단계마다 한 줄 한국어 주석을 단다.
- 씬·프리팹 수정은 Unity Editor(또는 `AssetDatabase` API)로 하고, 요청과 무관한 씬·에셋 자동 수정은 커밋에 섞지 않는다.

---

## 이슈 1. 출석 창 열고 닫기와 7칸 보상 표시

### 설명

HUD의 출석 버튼으로 출석 창을 열고 닫으며, 7칸에 데이터 에셋의 보상을 보여 준다. 아직 수령은 없다.

- 4.Domain: `AttendanceReward`(`[Serializable]`, `CurrencyType` 재화 종류와 `double` 금액, `Currency` 값으로 바꿔 줌), `AttendanceRewardTableSO`
- 데이터: `Assets/11.Data/AttendanceRewardTable.asset`. 1·2·4·5일차 골드 100, 3·6일차 젬 5, 7일차 젬 100
- 3.Manager: `AttendanceManager`(`SingletonBehaviour<AttendanceManager>`). 보상 표를 `[SerializeField]`로 받고 `GetReward(int day)`를 연다. 보상 표가 연결되지 않았으면 `InvalidOperationException`(ADR-9). GameScene의 `--- Manager ---` 아래에 둔다.
- 1.UI:
  - `UI_AttendanceButton`: HUD의 `AttendanceButton`에 붙여 누르면 출석 창을 켠다.
  - `UI_AttendancePopup`: `CloseButton`으로 창을 끈다. 이번 이슈에서는 `ClaimButton`을 누를 수 없게 두고, 칸 상태·연출 오브젝트(`CheckIcon`, `DoneCover`, `Highlight`, `ReadyBg`, `Sparkle`, `ReadyGlow`, `Fx*`, `Confetti`)를 모두 끈다.
  - `UI_AttendanceSlot`: 칸 7개에 붙여 `Amount`에 금액을, `Coin`에 재화 종류에 맞는 스프라이트(`UI_ic_gold`, `UI_ic_gem`)를 넣는다. 스프라이트는 `[SerializeField]`로 연결한다.
- 씬: GameScene의 `UI_AttendancePopup` 인스턴스를 처음에 꺼 둔다.

### 완료 조건

**EditMode 테스트로 확인** (`Tests/Editor/Attendance/AttendanceRewardTests.cs`)

- Given 재화 종류가 젬이고 금액이 100인 출석 보상이 있을 때
  When `Currency` 값으로 바꾸면
  Then 종류가 젬이고 금액이 100인 `Currency`가 나온다.

**Play로 확인**

- Given GameScene에 들어왔을 때
  When 아무것도 누르지 않으면
  Then 출석 창이 열려 있지 않다.
- Given 출석 창이 닫혀 있을 때
  When HUD의 `AttendanceButton`을 누르면
  Then 출석 창이 열리고 7칸에 "100 / 100 / 5 / 100 / 100 / 5 / 100"이 보이며, 1·2·4·5일차는 골드 아이콘, 3·6·7일차는 젬 아이콘이다.
- Given 출석 창이 열려 있을 때
  When `CloseButton`을 누르면
  Then 출석 창이 닫힌다.
- Given `AttendanceRewardTable.asset`의 3일차를 골드 300으로 바꿨을 때
  When 출석 창을 열면
  Then 3일차 칸에 300과 골드 아이콘이 보인다.
- Given `AttendanceManager`에 보상 표를 연결하지 않았을 때
  When Play를 시작하면
  Then Console에 `InvalidOperationException`이 보인다.

---

## 이슈 2. 오늘 출석 보상 받기

### 설명

「보상 수령」을 눌러 오늘 칸의 보상을 받는다. 받은 칸에는 체크가 찍히고, 같은 날에는 다시 받을 수 없다. 저장은 아직 하지 않으므로 Play를 다시 시작하면 처음으로 돌아간다.

- 4.Domain:
  - `Attendance` 엔티티와 `IReadOnlyAttendance`(ADR-1): `ClaimedCount`, `LastClaimDate`, `GetClaimedCountOn(today)`, `CanClaim(today)`, `GetClaimDay(today)`, `TryClaim(today)`, `DaysPerCycle`(7)
  - `IDateProvider`(ADR-5)
  - 이번 이슈에서는 바퀴 리셋(출석 규칙 5)을 넣지 않는다. 이슈 3에서 넣는다.
  - 생성자의 출석 규칙 10 검사도 넣지 않는다. 이 이슈에서는 매니저가 0칸·날짜 없음으로만 만들어 화면에 드러날 동작이 없으므로, 저장 값을 불러오는 이슈 4에서 넣는다.
- 5.Repository: `DeviceDateProvider`(`DateTime.Now.Date`)
- 3.Manager: `AttendanceManager`가 `new Attendance(0, null)`과 `new DeviceDateProvider()`로 시작하고, `Attendance`, `Today`, `TryClaim()`, `event Action OnAttendanceChanged`를 연다.
- 2.UseCase: `ClaimAttendanceUseCase`. `CanExecute()`는 오늘 받을 수 있는지 묻고, `Execute()`는 다시 확인한 뒤 `CurrencyManager.Add(보상)` → `AttendanceManager.TryClaim()` 순서로 부른다.
- 1.UI:
  - `UI_AttendancePopup`이 `OnEnable`에서 `OnAttendanceChanged`를 구독해 다시 그리고 `OnDisable`에서 해제한다.
  - `ClaimButton`은 `CanExecute()`로 켜고 끈다. `MessageText`는 받을 수 있으면 "오늘 출석 보상을 받으세요.", 아니면 "오늘 보상을 받았어요. 내일 또 오세요!"
  - `UI_AttendanceSlot`은 오늘 기준 받은 칸이면 `Check`·`DoneCover`(어두운 덮개)·`CheckIcon`을 켜고 재화 아이콘을 반투명하게 한다. 받지 않은 칸은 모두 끈다(흰색). 오늘 칸의 노란 배경과 반짝임은 이슈 5. 받은 칸 판단은 `GetClaimedCountOn(today)`만 쓴다.

### 완료 조건

**EditMode 테스트로 확인** (`Tests/Editor/Attendance/AttendanceTests.cs`)

- Given 받은 적 없는 출석 기록(0칸, 날짜 없음)일 때
  When 2026-12-08에 받을 수 있는지 물으면
  Then 받을 수 있고, 오늘 칸은 1일차다.
- Given 받은 적 없는 출석 기록일 때
  When 2026-12-08에 수령하면
  Then 수령이 성공하고, 저장된 받은 칸 수는 1, 마지막 수령 날짜는 2026-12-08이다.
- Given 2026-12-08에 1일차를 받은 기록일 때
  When 같은 날 2026-12-08에 수령하면
  Then 수령이 실패하고 기록은 바뀌지 않는다.
- Given 2026-12-08에 1일차를 받은 기록일 때
  When 다음 날 2026-12-09에 수령하면
  Then 2일차를 받고 저장된 받은 칸 수는 2다.
- Given 2026-12-08에 2일차를 받은 기록일 때
  When 사흘 뒤 2026-12-11에 받을 수 있는지 물으면
  Then 받을 수 있고, 오늘 칸은 3일차다 (누적).
- Given 2026-12-08에 2일차를 받은 기록일 때
  When 과거 날짜 2026-12-05에 받을 수 있는지 물으면
  Then 받을 수 있다 (시계 조작을 막지 않음).

**Play로 확인**

- Given Play를 막 시작해 오늘 받을 수 있을 때
  When 출석 창을 열면
  Then 7칸 모두 흰색이고 체크가 없으며, `ClaimButton`이 켜져 있고, "오늘 출석 보상을 받으세요."가 보인다.
- Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 누르면
  Then HUD의 골드가 100 늘고, 1일차 칸이 흰 배경에 어두운 덮개와 체크로 바뀌며, `ClaimButton`이 꺼지고 "오늘 보상을 받았어요. 내일 또 오세요!"가 보인다. 창은 열린 채로 남는다.
- Given 오늘 이미 받았을 때
  When 창을 닫았다 다시 열면
  Then 1일차 칸은 어두운 덮개와 체크가 남아 있고 `ClaimButton`은 꺼져 있다.
- Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 빠르게 여러 번 누르면
  Then 골드는 100만 늘어난다.
- Given 출석 창이 열려 있고 받을 수 있을 때 (수령 순서 확인)
  When 「보상 수령」을 누르면
  Then Console에 `CurrencyManager.Add`의 재화 로그가 출석 기록 변경(`OnAttendanceChanged`)보다 먼저 찍히고, `OnAttendanceChanged`를 받은 화면은 이미 늘어난 골드를 보여 준다.
  - `ClaimAttendanceUseCase`는 `CurrencyManager`와 `AttendanceManager` 싱글톤을 직접 부르므로 EditMode 테스트로 순서를 확인하지 않고 Play로 확인한다. 정의서와 다른 점이라 `prd.md` 「정의서와 다른 곳」에 적어 둔다.

---

## 이슈 3. 7칸 한 바퀴와 다시 시작

### 설명

7일차를 받은 당일에는 7칸이 모두 체크로 보이고, 다른 날에는 체크가 지워진 채 1일차부터 다시 받는다. 리셋은 수령할 때 저장값에 반영된다(출석 규칙 5~7).

- 4.Domain: `Attendance.GetClaimedCountOn(today)`에 바퀴 리셋을 넣는다. 저장된 받은 칸 수가 7이고 오늘이 마지막 수령 날짜와 다른 날이면 0이다. `CanClaim`, `GetClaimDay`, `TryClaim`은 이 값을 쓴다.
- 1.UI: 바뀌는 코드는 없다. 이슈 2의 화면이 `GetClaimedCountOn`을 쓰므로 그대로 리셋이 보인다.

### 완료 조건

**EditMode 테스트로 확인** (`Tests/Editor/Attendance/AttendanceTests.cs`에 추가)

- Given 2026-12-08에 7일차를 받은 기록일 때
  When 같은 날 2026-12-08에 물으면
  Then 받을 수 없고, 오늘 기준 받은 칸 수는 7이다.
- Given 2026-12-08에 7일차를 받은 기록일 때
  When 다음 날 2026-12-09에 물으면
  Then 오늘 기준 받은 칸 수는 0, 오늘 칸은 1일차이고, 저장된 받은 칸 수는 7 그대로다.
- Given 2026-12-08에 7일차를 받은 기록일 때
  When 2026-12-09에 수령하면
  Then 1일차를 받고 저장된 받은 칸 수는 1, 마지막 수령 날짜는 2026-12-09다.
- Given 2026-12-08에 7일차를 받은 기록일 때
  When 과거 날짜 2026-12-01에 물으면
  Then 오늘 기준 받은 칸 수는 0이다.
- Given 0~7칸의 올바른 기록과 아무 날짜일 때
  When 받을 수 있는 날에 오늘 칸을 물으면
  Then 오늘 칸은 언제나 1~7 안에 있다.

**Play로 확인** (기기 날짜를 바꿔 확인한다)

- Given 1~7일차를 날짜를 하루씩 바꿔 가며 받아 7일차까지 받았을 때
  When 같은 날 창을 다시 열면
  Then 7칸 모두 체크로 보이고 `ClaimButton`은 꺼져 있다.
- Given 7일차를 받은 뒤 기기 날짜를 다음 날로 바꾸고 Play를 다시 시작하지 않은 채
  When 창을 닫았다 다시 열면
  Then 체크와 덮개가 모두 지워지고, 받으면 1일차 보상(골드 100)을 받는다.

---

## 이슈 4. 출석 기록 저장

### 설명

수령하면 바로 저장되어 앱을 껐다 켜도 기록이 남는다. 출석 기록은 계정마다 따로 센다. 망가진 저장 값은 0칸으로 불러온다.

- 4.Domain:
  - `IAttendanceRepository` (`Save(Attendance)`, `Attendance Load()`)
  - `Attendance` 생성자가 출석 규칙 10(0칸·날짜 없음 또는 1~7칸·날짜 있음)을 검사해 어긋나면 예외를 던진다(ADR-2).
- 5.Repository: `PlayerPrefsAttendanceRepository`
  - 키: `{이메일}_Attendance_ClaimedCount`(int), `{이메일}_Attendance_LastClaimDate`(`yyyy-MM-dd`, InvariantCulture). 받은 적 없으면 날짜 키가 없다.
  - 읽은 값이 출석 규칙 10에 맞지 않으면 생성자에 넘기기 전에 `new Attendance(0, null)`로 불러온다(ADR-2).
  - 저장 후 바로 `PlayerPrefs.Save()`.
- 3.Manager: `AttendanceManager.OnAwake`에서 `AccountManager.Instance.Email`로 저장소를 만들어 불러온다. 이메일이 없으면 경고를 남기고 저장소를 `null`로, 기록을 0칸으로 둔다. LoginScene은 열지 않는다(ADR-4). `Save()`는 저장소가 `null`이면 건너뛴다.
- `SaveManager`(ADR-7): 저장 경로를 `SaveAll()`(재화 → 출석 → 업그레이드, 저장 뒤 dirty 끔) 하나로 합친다. `SaveIfDirty()`는 dirty일 때 `SaveAll()`을 부르고, `OnAttendanceChanged`를 받으면 바로 `SaveAll()`을 부른다.

### 완료 조건

**EditMode 테스트로 확인** (`Tests/Editor/Attendance/AttendanceTests.cs`에 추가)

- Given 받은 칸 수가 -1이거나 8일 때
  When `Attendance`를 만들면
  Then 예외가 난다.
- Given 받은 칸 수가 0이고 마지막 수령 날짜가 있을 때
  When `Attendance`를 만들면
  Then 예외가 난다.
- Given 받은 칸 수가 1 이상이고 마지막 수령 날짜가 없을 때
  When `Attendance`를 만들면
  Then 예외가 난다.
- Given 0칸·날짜 없음, 또는 1~7칸·날짜 있음일 때
  When `Attendance`를 만들면
  Then 예외 없이 만들어진다.
- 저장소의 보정과 매니저의 불러오기는 PlayerPrefs와 `SingletonBehaviour`를 쓰므로 아래 Play로 확인한다(ADR-2). 이슈 2·3의 EditMode 테스트도 계속 통과해야 한다.

**Play로 확인**

- Given 로그인해 오늘 1일차를 받았을 때
  When Play를 멈췄다가 같은 계정으로 다시 로그인해 출석 창을 열면
  Then 1일차가 체크된 채이고 `ClaimButton`은 꺼져 있으며, 받은 골드도 남아 있다.
- Given 「보상 수령」을 누른 직후
  When 5초가 지나기 전에 Play를 멈추고 다시 시작하면
  Then 출석 기록과 재화가 모두 저장되어 있다.
- Given 받을 수 있을 때 (저장 순서 확인)
  When 「보상 수령」을 누른 직후 PlayerPrefs를 확인하면
  Then 재화 키에는 보상이 더해진 금액이, 출석 키에는 늘어난 받은 칸 수가 저장되어 있다. 즉시 저장이 재화 → 출석 → 업그레이드 순서로 한 번에 일어난다(ADR-7).
- Given A 계정이 오늘 1일차를 받았을 때
  When 로그아웃 후 B 계정으로 로그인해 출석 창을 열면
  Then B 계정은 1일차를 받을 수 있다.
- Given 출석 기록이 없는 기존 계정(이 기능 이전에 가입)일 때
  When 로그인해 출석 창을 열면
  Then 1일차를 받을 수 있다.
- Given PlayerPrefs의 `{이메일}_Attendance_ClaimedCount`를 3, 날짜 키를 지운 망가진 값으로 바꿨을 때
  When 로그인해 출석 창을 열면
  Then 체크가 없고 1일차를 받을 수 있다.
- Given 업그레이드를 산 직후 수령했을 때
  When 바로 Play를 멈추고 다시 시작하면
  Then 업그레이드 레벨, 재화, 출석 기록이 모두 남아 있다.
- Given LoginScene을 거치지 않고 GameScene에서 Play를 시작했을 때
  When 씬이 LoginScene으로 바뀌면
  Then Console에 `AttendanceManager`의 경고가 보이고, 출석 기록 키는 저장되지 않는다.

---

## 이슈 5. 수령 가능·수령 연출

### 설명

받을 수 있을 때는 오늘 칸과 창이 반짝이고, 받으면 `Confetti`가 켜진다. 애니메이션 없이 켜고 끄기만 한다.

- 1.UI:
  - `UI_AttendanceSlot`: 오늘 칸이고 받을 수 있으면 `Highlight`, `ReadyBg`(노란 배경), `Sparkle`을 켠다.
  - `UI_AttendancePopup`: 받을 수 있으면 `ReadyGlow`, `FxGlow`, `FxRays`, `FxSparkle`을 켠다. `private bool _justClaimed`를 들고, `Execute()`가 `true`를 돌려주면 켜서 `Confetti`를 보이며 `OnDisable`에서 끈다(ADR-8).

### 완료 조건

**EditMode 테스트로 확인**

- 없음. 화면 오브젝트를 켜고 끄는 일이라 Play로 확인한다.

**Play로 확인**

- Given 오늘 받을 수 있을 때
  When 출석 창을 열면
  Then 오늘 칸의 `Highlight`·`ReadyBg`(노란 배경)·`Sparkle`과 `ReadyGlow`·`FxGlow`·`FxRays`·`FxSparkle`이 보이고, `Confetti`는 보이지 않는다. 다른 칸의 강조 오브젝트는 꺼져 있다. 받으면 그 칸은 노란 배경이 꺼져 흰 배경이 되고, `DoneCover`(어두운 덮개)와 체크가 보인다.
- Given 출석 창이 열려 있고 받을 수 있을 때
  When 「보상 수령」을 누르면
  Then 반짝임 오브젝트가 모두 꺼지고 `Confetti`가 보인다.
- Given 방금 받아 `Confetti`가 보일 때
  When 창을 닫았다 다시 열면
  Then `Confetti`는 보이지 않는다.
- Given 7일차 칸(`ReadyBg`가 없는 칸)이 오늘 칸일 때
  When 출석 창을 열면
  Then 오류 없이 `Highlight`와 `Sparkle`이 보인다.

---

## 이슈 6. HUD 알림 점과 앱 복귀 갱신

### 설명

오늘 받을 수 있으면 HUD의 `RedDot`이 켜지고, 받으면 꺼진다. 앱이 포그라운드로 돌아오면 `RedDot`과 열린 출석 창을 다시 그린다(ADR-3).

- 3.Manager: `AttendanceManager`에 `event Action OnTodayRefreshed`를 두고, `OnApplicationPause(false)`에서 한 번 낸다. 저장은 부르지 않는다.
- 1.UI:
  - `UI_AttendanceButton`: `RedDot`을 `ClaimAttendanceUseCase.CanExecute()`로 켜고 끈다. `OnEnable`에서 `OnAttendanceChanged`·`OnTodayRefreshed`를 구독하고 바로 그리며, `OnDisable`에서 해제한다. 버튼을 누를 때도 다시 그린다.
  - `UI_AttendancePopup`: `OnTodayRefreshed`도 구독해 다시 그린다.
- 먼저 `RedDot`이 `AttendanceButton` 아래에 있는지 확인한다.

### 완료 조건

**EditMode 테스트로 확인**

- 없음. 이벤트와 화면 갱신은 Play로 확인한다.

**Play로 확인**

- Given 오늘 받을 수 있을 때
  When GameScene에 들어오면
  Then HUD의 `RedDot`이 보인다.
- Given `RedDot`이 보일 때
  When 출석 창에서 「보상 수령」을 누르면
  Then `RedDot`이 꺼진다.
- Given 오늘 이미 받아 `RedDot`이 꺼져 있을 때
  When 기기 날짜를 다음 날로 바꾸고 에디터의 일시 정지 버튼을 눌렀다 풀면
  Then `RedDot`이 켜진다.
- Given 오늘 이미 받은 상태로 출석 창이 열려 있을 때
  When 기기 날짜를 다음 날로 바꾸고 에디터의 일시 정지 버튼을 눌렀다 풀면
  Then 출석 창이 다음 칸을 받을 수 있는 상태로 다시 그려진다.
- Given 앱 복귀로 `OnTodayRefreshed`가 났을 때
  When PlayerPrefs를 확인하면
  Then 출석 기록이 다시 저장되지 않았다.
- Given 오늘 이미 받아 `RedDot`이 꺼져 있을 때
  When 기기 날짜를 다음 날로 바꾸고 `AttendanceButton`을 누르면
  Then `RedDot`이 켜지고 출석 창이 받을 수 있는 상태로 열린다.

---

## 이슈 7. 보상 표 검사와 수령 막기

### 설명

보상 표의 칸 수가 7이 아니거나 금액이 0 이하이면 오류 로그를 남기고 수령을 막는다. 나머지 게임은 그대로 동작한다(ADR-9).

- 3.Manager: `AttendanceManager.OnAwake`에서 보상 표를 검사해 무엇이 틀렸는지 `Debug.LogError`로 남기고 `IsRewardTableValid`를 `false`로 둔다. `TryClaim()`은 이때 `false`를 돌려준다.
- 2.UseCase: `ClaimAttendanceUseCase.CanExecute()`가 `IsRewardTableValid`도 묻는다.
- 1.UI: `UI_AttendancePopup`은 표가 잘못됐으면 `MessageText`에 "출석 보상을 불러오지 못했습니다."를 보인다. `UI_AttendanceSlot`은 보상이 없는 칸의 `Amount`를 비우고 `Coin`을 끈다.

### 완료 조건

**EditMode 테스트로 확인**

- 없음. 검사는 매니저 `OnAwake`에 있으므로 Play로 확인한다. 이슈 1~3의 EditMode 테스트가 계속 통과해야 한다.

**Play로 확인**

- Given 보상 표에 6칸만 있을 때
  When Play를 시작하면
  Then Console에 칸 수가 틀렸다는 오류 로그가 보인다.
- Given 보상 표에 6칸만 있을 때
  When 출석 창을 열면
  Then "출석 보상을 불러오지 못했습니다."가 보이고, `ClaimButton`이 꺼져 있으며, 7일차 칸의 금액과 아이콘이 비어 있다. HUD의 `RedDot`은 꺼져 있다.
- Given 보상 표의 2일차 금액이 0일 때
  When Play를 시작해 출석 창을 열면
  Then Console에 금액이 틀렸다는 오류 로그가 보이고, 수령이 막혀 있다.
- Given 보상 표가 잘못돼 수령이 막혀 있을 때
  When 카피바라를 누르고 업그레이드를 사면
  Then 골드와 업그레이드는 평소대로 동작한다.
- Given 보상 표가 잘못된 동안 출석 창을 열었다 닫은 계정일 때
  When 보상 표를 올바르게 고치고 다시 Play하면
  Then 출석 기록은 그대로이고, 이어서 다음 칸을 받을 수 있다.

---

## 수직 슬라이싱 점검

기준: "이 이슈만 끝내도 화면에서 보여 줄 수 있는 동작이 있는가?"

| # | 보여 줄 수 있는 동작 | 판정 |
| --- | --- | --- |
| 1 | HUD 버튼으로 창을 열어 에셋의 보상 7칸을 본다 | 통과 |
| 2 | 수령하면 골드가 늘고 체크가 찍힌다 | 고침: 생성자의 규칙 10 검사는 이 이슈에서 화면에 드러나지 않는 도메인 계층 작업이라 이슈 4로 옮겼다 |
| 3 | 기기 날짜를 바꾸면 7일차 다음 날 1일차로 돌아간 화면이 보인다 | 통과: 도메인만 고치지만 이슈 2의 화면에 그대로 드러난다 |
| 4 | 앱을 껐다 켜도 기록이 남고, 망가진 저장 값은 0칸으로 보인다 | 통과: 규칙 10 검사가 망가진 저장 값의 화면 동작과 함께 들어왔다 |
| 5 | 받을 수 있을 때 반짝이고 받으면 `Confetti`가 보인다 | 통과 |
| 6 | `RedDot`이 켜지고 꺼지며 앱 복귀 때 갱신된다 | 통과 |
| 7 | 보상 표가 잘못되면 안내 문구가 보이고 수령이 막힌다 | 통과 |
