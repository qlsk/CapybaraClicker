# 출석체크 PRD

- 기준 문서: [`spec-fixed.md`](spec-fixed.md) (규칙의 원본. 이 문서와 다르면 `spec-fixed.md`를 따른다. 단, 3장 기술 결정이 정의서를 바꾸는 곳은 3장을 따르고, 「정의서에 반영할 것」에 모아 둔다)
- 상태: 초안 (기술 결정 ADR-1~9 모두 결정. 구조 결정은 ADR-6)

## 정의서와 다른 곳

이 PRD와 [`issues.md`](issues.md)가 `spec-fixed.md`와 다르게 정한 곳이다. 정의서를 고칠 때 이 목록을 따른다. ADR로 정한 규칙 변경은 3장 「정의서에 반영할 것」에 자세히 있다.

| 무엇 | 정의서 | 이 문서 | 이유 |
| --- | --- | --- | --- |
| 수령 순서 확인 | 「2계층 UseCase」에 재화를 먼저 더하고 출석을 기록한다고만 적었고, 「테스트 (EditMode)」에는 `Attendance` 도메인 규칙만 있다 | 수령 순서(재화 → 출석)와 즉시 저장 순서(재화 → 출석 → 업그레이드)는 **Play로 확인**한다 (`issues.md` 이슈 2, 이슈 4) | `ClaimAttendanceUseCase`와 `SaveManager`는 `CurrencyManager`·`AttendanceManager` 싱글톤을 직접 불러 EditMode 테스트로 순서를 확인할 수 없다 |
| 앱 복귀 때 다시 그리기 | 「HUD 알림 점」, 자정 관련 엣지 케이스 | 3장 ADR-3 | 「정의서에 반영할 것」 참고 |
| 즉시 저장 범위와 dirty 표시 | 「저장」 | 3장 ADR-7 | 「정의서에 반영할 것」 참고 |
| 보상 표 오류 시 수령 막기 | 「보상」 | 3장 ADR-9 | 「정의서에 반영할 것」 참고 |
| 생성자 검사와 저장소 보정, 파일 구성 | 「4계층 Domain」, 「5계층 Repository」 | 3장 ADR-2, ADR-6 | 「정의서에 반영할 것」 참고 |

## 1. 개요

### 목적

플레이어가 매일 게임에 들어올 이유를 만든다. 하루에 한 번 출석 창에서 보상(골드나 젬)을 받고, 7일을 채우면 젬 업그레이드를 여러 단계 살 수 있는 큰 보상을 받는다.

### 핵심 규칙 요약

| 항목 | 내용 | 기준 |
| --- | --- | --- |
| 출석 방식 | 누적 출석. 빠진 날이 있어도 다음 칸을 받는다 | 출석 규칙 1 |
| 하루의 기준 | 기기 현지 시각 자정. 오늘 ≠ 마지막 수령 날짜이면 받을 수 있다 | 출석 규칙 2~4 |
| 한 바퀴 | 7칸. 7일차를 받은 날과 다른 날 1일차부터 다시 돈다 | 출석 규칙 5~7 |
| 보상 | 1·2·4·5일차 골드 100, 3·6일차 젬 5, 7일차 젬 100. 데이터 에셋에 둔다 | 보상 |
| 저장 | 계정마다 따로, 수령 즉시 재화 → 출석 순서로 저장 | 출석 규칙 9, 저장 |
| 화면 | HUD 출석 버튼으로 창을 열고, 「보상 수령」 하나로 오늘 칸을 받는다 | 화면 흐름 |

### 대상 화면과 에셋

- 프리팹: `Assets/10.UI/Prefabs/UI_AttendancePopup.prefab`, `HUD.prefab`의 `AttendanceButton`·`RedDot`
- 데이터: `Assets/11.Data/AttendanceRewardTable.asset`
- 코드: `Assets/01.Scripts/OutGame/Attendance/`, `Assets/01.Scripts/UI/Attendance/` (파일 구성은 ADR-6)

## 2. 사용자 스토리

각 스토리의 세부 동작은 `spec-fixed.md`의 해당 절을 따른다.

### US-1. 출석 창 열기

플레이어로서, HUD의 출석 버튼을 눌러 7칸의 보상과 내 출석 현황을 보고 싶다.

- [ ] `AttendanceButton`을 누르면 `UI_AttendancePopup`이 열린다. 게임에 들어올 때 자동으로 열리지 않는다.
- [ ] 7칸에 보상 표의 금액과 재화 종류에 맞는 아이콘이 보인다.
- [ ] 받은 칸은 흰 배경에 어두운 덮개와 체크가 보인다. 받을 수 있는 오늘 칸은 노란 배경으로 반짝인다.
- [ ] `CloseButton`으로 닫는다.

### US-2. 오늘 보상 받기

플레이어로서, 하루에 한 번 「보상 수령」을 눌러 오늘 칸의 보상을 받고 싶다.

- [ ] 받을 수 있으면 `ClaimButton`이 켜지고 "오늘 출석 보상을 받으세요."가 보인다.
- [ ] 누르면 오늘 칸의 재화가 늘고, 오늘 칸이 받은 칸으로 바뀌고, `Confetti`가 켜진다.
- [ ] 받은 뒤에는 `ClaimButton`이 꺼지고 "오늘 보상을 받았어요. 내일 또 오세요!"가 보인다. 창은 열린 채로 남는다.
- [ ] 빠르게 여러 번 눌러도 한 번만 받는다.

### US-3. 빠진 날이 있어도 이어서 받기

가끔 들어오는 플레이어로서, 며칠 빠져도 다음 칸 보상을 이어서 받고 싶다.

- [ ] 하루 이상 빠져도 다음 칸을 받는다 (누적).

### US-4. 한 바퀴를 채우고 다시 시작하기

꾸준히 들어오는 플레이어로서, 7일차의 큰 보상을 받고 다음 바퀴를 이어 가고 싶다.

- [ ] 7일차를 받은 당일에는 7칸 모두 받은 칸으로 보인다.
- [ ] 다른 날 창을 열면 체크가 지워지고 1일차를 받을 수 있다.

### US-5. 받을 수 있음을 알아채기

플레이어로서, 창을 열지 않아도 오늘 받을 보상이 있는지 알고 싶다.

- [ ] 받을 수 있을 때 HUD의 `RedDot`이 켜지고, 받으면 꺼진다.
- [ ] 앱을 백그라운드에 두었다가 자정이 지난 뒤 돌아오면 `RedDot`이 바로 갱신된다 (ADR-3).
- [ ] 게임을 켜 둔 채 포그라운드에서 자정이 지나면, 늦어도 출석 창을 여는 순간 `RedDot`이 갱신된다.

### US-6. 내 출석 기록 지키기

계정을 가진 플레이어로서, 앱을 껐다 켜거나 다른 계정으로 바꿔도 내 출석 기록이 맞게 남기를 바란다.

- [ ] 수령 즉시 저장되어 앱을 강제 종료해도 기록이 남는다.
- [ ] 출석 기록은 계정마다 따로 센다. 기록이 없는 계정은 가입 당일 1일차를 받는다.
- [ ] 저장 값이 망가졌으면 0칸, 받은 날짜 없음으로 시작한다.

### US-7. 보상 값 바꾸기 (기획자)

기획자로서, 코드를 고치지 않고 칸별 보상을 바꾸고 싶다.

- [ ] `AttendanceRewardTable.asset`에서 칸별 재화 종류와 금액을 바꿀 수 있다.
- [ ] 재화 종류를 바꾸면 칸의 아이콘도 따라 바뀐다.
- [ ] 칸 수가 7이 아니거나 금액이 0 이하이면 오류 로그가 남고, 수령이 막히며 출석 창에 안내 문구가 보인다 (ADR-9).

## 3. 기술 결정

`spec-fixed.md`의 「기술 결정 TODO」를 ADR 형식으로 옮긴다. 전체 구조를 고른 결정은 ADR-6에 두고, 나머지는 그 구조를 따라 정한다. 정해지면 `spec-fixed.md`의 「데이터 구조」·「저장」 절을 함께 고친다.

| ADR | 주제 | spec-fixed TODO | 상태 |
| --- | --- | --- | --- |
| ADR-1 | 오늘 기준 받은 칸 수를 계산하는 곳과 이름 | 1 | 결정 |
| ADR-2 | 올바른 출석 기록을 어디서 강제할지 | 2 | 결정 |
| ADR-3 | `RedDot`을 다시 그리는 방법 | 3 | 결정 |
| ADR-4 | 로그인하지 않은 상태의 처리 위치 | 4 | 결정 |
| ADR-5 | "오늘"을 주는 방식 | 5 | 결정 |
| ADR-6 | 파일, 폴더, 이름 구성 (전체 구조) | — | 결정 |
| ADR-7 | 즉시 저장과 `SaveManager`의 dirty 표시의 관계 | 6 | 결정 |
| ADR-8 | `Confetti`의 "방금 받음" 상태를 누가 들지 | 7 | 결정 |
| ADR-9 | 보상 표 검사 위치와 실패 시 동작 | 8 | 결정 |

### 정의서에 반영할 것

아래 결정은 `spec-fixed.md`의 규칙이나 문구를 바꾼다. 이 PRD가 확정되면 정의서를 함께 고친다.

| ADR | 정의서의 자리 | 바뀌는 내용 |
| --- | --- | --- |
| ADR-3 | 「HUD 알림 점」, 엣지 케이스 "창을 열어 둔 채 자정이 지남"·"게임을 켜 둔 채 자정이 지남" | 앱이 포그라운드로 돌아올 때도 `RedDot`과 열린 출석 창을 다시 그린다 |
| ADR-7 | 「저장」 | 즉시 저장은 재화 → 출석 → 업그레이드 전체 저장이며, 저장 뒤 dirty 표시를 끈다 |
| ADR-9 | 「보상」 | 보상 표가 잘못되면 오류 로그와 함께 수령을 막고, 출석 창에 안내 문구를 보인다 |
| ADR-2, ADR-6 | 「4계층 Domain」, 「5계층 Repository」 | 생성자가 규칙 10 전체를 검사하고, 저장소는 생성 전에 보정한다. 파일 구성은 ADR-6 표를 따른다 |

### ADR-1. 오늘 기준 받은 칸 수를 계산하는 곳과 이름

- 상태: 결정
- 관련: 출석 규칙 5~7, 기술 결정 TODO 1, ADR-6
- **Context**
  - 저장된 받은 칸 수와 오늘 기준 받은 칸 수가 다르다. 7일차를 받은 다음 날 저장값은 7이고 오늘 기준 값은 0이다(규칙 5, 7).
  - 화면과 판정은 오늘 기준 값을 쓰고, 저장값은 수령할 때만 바뀐다. 계산을 어디에 두고 어떤 이름으로 열지 정해야 한다.
- **Decision**
  - 계산은 `Attendance` 엔티티의 메서드에 두고, 모든 규칙 메서드는 오늘 날짜를 `DateTime today` 인자로 받는다.

    | 멤버 | 뜻 | `Upgrade`에서 대응하는 것 |
    | --- | --- | --- |
    | `int ClaimedCount` | 저장된 받은 칸 수 (0~7) | `Level` |
    | `DateTime? LastClaimDate` | 마지막 수령 날짜 (없으면 `null`) | — |
    | `int GetClaimedCountOn(DateTime today)` | 오늘 기준 받은 칸 수 (0~7). 규칙 5를 적용한다 | `Effect` (계산 값) |
    | `bool CanClaim(DateTime today)` | 받을 수 있음. 규칙 3 | `IsMaxLevel` (반대 뜻) |
    | `int GetClaimDay(DateTime today)` | 오늘 칸 (1~7). 받을 수 있을 때 쓴다 | — |
    | `bool TryClaim(DateTime today)` | 수령. 받을 수 없으면 `false`, 받으면 저장값을 바꾼다. 규칙 6 | `TryLevelUp()` |

  - `IReadOnlyAttendance`는 `TryClaim`을 뺀 멤버를 모두 연다. `TryClaim`은 `AttendanceManager`만 부른다.
- **Alternatives**
  - **매니저에서 계산**: 고르지 않았다. 규칙이 3계층으로 새어 "규칙과 계산은 Domain에 모은다"(outgame.md)에 어긋나고, 매니저는 `SingletonBehaviour`라 EditMode 테스트가 어렵다.
  - **불러올 때 리셋을 저장값에 반영**: 7일차 다음 날 불러오면 저장값을 0으로 바꾸는 방식이다. 고르지 않았다. 규칙 7(리셋은 수령할 때 저장)에 어긋나고, 창을 열기만 해도 저장할 것이 생긴다.
- **Consequences**
  - 좋은 점: 규칙 3, 5, 6, 7이 엔티티 하나에 모여, `spec-fixed.md`의 테스트 목록을 날짜만 바꿔 EditMode로 모두 확인할 수 있다.
  - 좋은 점: `Level`/`TryLevelUp`과 모양이 대응해 업그레이드 코드를 읽어 본 사람이 바로 읽는다.
  - 단점: 저장값 `ClaimedCount`와 오늘 기준 값 `GetClaimedCountOn`이 둘 다 열려 있어, UI가 저장값을 잘못 읽을 수 있다. 검수할 때 UI가 `GetClaimedCountOn`만 쓰는지 확인한다.
  - 단점: 부를 때마다 날짜를 넘겨야 해서 호출하는 쪽 코드가 길어진다.

### ADR-2. 올바른 출석 기록을 어디서 강제할지

- 상태: 결정
- 관련: 출석 규칙 10, 기술 결정 TODO 2, ADR-6
- **Context**
  - 규칙 10은 "0칸·날짜 없음" 또는 "1~7칸·날짜 있음"만 올바르다고 정했다. 망가진 저장 값은 0칸·날짜 없음으로 불러와야 한다.
  - 정의서의 「4계층 Domain」은 생성자가 0~7만 막는다고 적혀 있고, 「5계층 Repository」는 망가진 값 목록을 따로 들고 있어 둘이 어긋난다.
- **Decision**
  - `Attendance` 생성자가 규칙 10 전체를 검사하고, 어긋나면 예외(`ArgumentOutOfRangeException`, `ArgumentException`)를 던진다. 엔티티는 항상 올바른 상태로만 있다.
  - `PlayerPrefsAttendanceRepository`는 읽은 값을 생성자에 넘기기 **전에** 규칙 10에 맞는지 보고, 맞지 않으면 `new Attendance(0, null)`로 불러온다. `PlayerPrefsUpgradeRepository`가 레벨을 `Clamp`한 뒤 `new Upgrade`를 만드는 것과 같은 순서다.
  - 한 바퀴의 칸 수 7은 `Attendance.DaysPerCycle` 상수 하나로 둔다. 생성자, 저장소, 보상 표 검사가 모두 이 상수를 쓴다.
- **Alternatives**
  - **저장소가 생성자 예외를 잡아 기본값으로 바꿈**: 고르지 않았다. 예외를 흐름 제어에 쓰게 되고, 다른 버그로 난 예외까지 삼킨다.
  - **도메인에 검사 메서드(`IsValid`)를 따로 둠**: 고르지 않았다. 지금 쓰는 곳이 저장소 하나뿐이고, 업그레이드에 없는 모양이라 미리 만드는 추상화가 된다(CLAUDE.md 「작업 방식」).
  - **생성자는 검사하지 않고 저장소만 검사**: 고르지 않았다. 엔티티가 잘못된 상태로 만들어질 수 있고, 테스트로 막을 곳이 없어진다.
- **Consequences**
  - 좋은 점: 매니저와 UI는 엔티티가 늘 올바르다고 믿고 쓸 수 있다. 생성자 검사는 EditMode로 확인한다.
  - 좋은 점: 업그레이드의 생성자 검사와 저장소 보정 방식을 그대로 따른다.
  - 단점: 규칙 10이 생성자와 저장소 두 곳에 적힌다. 한쪽을 바꾸면 다른 쪽도 고쳐야 한다.
  - 단점: 저장소의 보정은 PlayerPrefs를 쓰므로 이번 EditMode 테스트 범위에 들지 않는다. 기존 저장소들도 테스트가 없다.

### ADR-3. `RedDot`을 다시 그리는 방법

- 상태: 결정
- 관련: HUD 알림 점, 기술 결정 TODO 3, ADR-6, ADR-7
- **Context**
  - `RedDot`은 받을 수 있을 때 켜고 받으면 끈다. 게임을 켜 둔 채 자정이 지나면 받을 수 있게 되지만 이를 알리는 이벤트가 없다.
  - 모바일에서 자정을 넘기는 흔한 경우는 앱을 백그라운드에 두었다가 다음 날 돌아오는 것이다. 이때 출석 창을 열기 전까지 `RedDot`이 꺼져 있으면 알림 점의 의미가 없다.
  - 매니저는 UI를 모르고, UI는 `Update`에서 값을 읽지 않는다. `SaveManager`는 `OnAttendanceChanged`에 즉시 저장을 걸어 둔다(ADR-7).
- **Decision**
  - HUD의 `AttendanceButton`에 `UI_AttendanceButton`을 붙인다. 이 스크립트가 출석 창 열기와 `RedDot` 표시를 맡는다.
  - `RedDot`을 켤지는 `ClaimAttendanceUseCase.CanExecute()`로 정한다. UI에는 날짜 규칙을 두지 않는다.
  - `AttendanceManager`에 새 이벤트 `event Action OnTodayRefreshed`를 둔다. 뜻은 "오늘 날짜를 다시 확인했으니 다시 그려라"이고, 출석 기록은 바뀌지 않았으므로 저장을 부르지 않는다.
  - `AttendanceManager.OnApplicationPause(false)`(앱이 포그라운드로 돌아옴)에서 `OnTodayRefreshed`를 한 번 낸다. `SaveManager`가 `OnApplicationPause(true)`에서 저장하는 것과 짝을 이루는 자리다.
  - 다시 그리는 시점은 아래 네 가지다. 모두 `OnEnable`에서 구독하고 `OnDisable`에서 해제한다(`UI_Currency`와 같은 방식).

    | 시점 | `UI_AttendanceButton` (`RedDot`) | `UI_AttendancePopup` (열려 있을 때) |
    | --- | --- | --- |
    | 켜질 때 (`OnEnable`) | 다시 그림 | 다시 그림 |
    | `OnAttendanceChanged` (수령) | 다시 그림 | 다시 그림 |
    | `OnTodayRefreshed` (앱 복귀) | 다시 그림 | 다시 그림 |
    | `AttendanceButton`을 누름 | 다시 그림 | 창이 켜지며 `OnEnable`로 그림 |

- **Alternatives**
  - **`Update`나 코루틴으로 자정을 계속 확인**: 고르지 않았다. UI가 `Update`에서 값을 읽지 않는다는 outgame.md 규칙에 어긋나고, 정의서가 "열린 창의 자정 실시간 갱신"을 만들지 않기로 했다.
  - **앱 복귀 때 `OnAttendanceChanged`를 다시 냄**: 고르지 않았다. 새 이벤트가 필요 없지만, `SaveManager`가 이 이벤트에 즉시 저장을 걸어 두어 앱이 돌아올 때마다 바뀌지 않은 값을 저장한다. 이벤트 이름의 뜻("바뀌었다")과도 다르다.
  - **정의서대로 출석 창을 열 때만 다시 그림**: 고르지 않았다. 새 이벤트가 필요 없지만, 앱을 백그라운드에 두었다가 다음 날 돌아온 플레이어에게 `RedDot`이 꺼져 보인다.
  - **매니저가 HUD를 직접 갱신**: 고르지 않았다. 매니저는 UI를 모른다는 규칙에 어긋난다.
- **Consequences**
  - 좋은 점: 앱 복귀 때 `RedDot`과 열린 창이 오늘 날짜에 맞게 다시 그려져, 다음 날 돌아온 플레이어가 바로 알아챈다.
  - 좋은 점: 상태 변경(`OnAttendanceChanged`, 저장 있음)과 다시 그리기 요청(`OnTodayRefreshed`, 저장 없음)이 이름으로 나뉜다.
  - 단점: 매니저 이벤트가 둘이 되어, UI는 둘 다 구독하고 해제해야 한다. 하나를 빠뜨리면 그 시점에만 갱신되지 않는다.
  - 단점: 앱을 켜 둔 채 포그라운드에서 자정을 넘기면 여전히 출석 창을 열 때까지 `RedDot`이 갱신되지 않는다.
  - 단점: 앱 복귀 이벤트는 EditMode가 아니라 Play로 확인한다. 에디터에서는 일시 정지 버튼을 눌렀다 풀면 `OnApplicationPause`가 불린다.
  - 정의서 변경: 「HUD 알림 점」과 자정 관련 엣지 케이스에 앱 복귀 갱신을 더한다.

### ADR-4. 로그인하지 않은 상태의 처리 위치

- 상태: 결정
- 관련: 출석 규칙 11, 기술 결정 TODO 4, ADR-6
- **Context**
  - LoginScene을 거치지 않고 GameScene을 열면 로그인한 이메일이 없다. 이때 출석 기록은 저장하지 않아야 한다(규칙 11).
  - `CurrencyManager`와 `UpgradeManager`는 저장소를 `null`로 두고 `Save()`에서 건너뛴다.
- **Decision**
  - `AttendanceManager.OnAwake`에서 이메일이 없으면 경고를 남기고, 저장소를 만들지 않으며(`null`), `new Attendance(0, null)`로 채운다.
  - `AttendanceManager.Save()`는 저장소가 `null`이면 아무것도 하지 않는다(`UpgradeManager.Save()`와 같은 방식).
  - LoginScene을 여는 일은 정의서대로 `CurrencyManager`에 맡기고, `AttendanceManager`는 열지 않는다.
  - 씬이 바뀌기 전 짧은 순간의 수령은 막지 않는다.
- **Alternatives**
  - **`ClaimAttendanceUseCase.CanExecute()`에서 로그인 여부를 검사해 수령을 막음**: 고르지 않았다. 유스케이스가 `AccountManager`까지 알게 된다. 그 순간 받은 보상은 재화 저장소도 `null`이라 어디에도 저장되지 않으므로 막아서 얻는 것이 없다.
  - **`AttendanceManager`도 LoginScene을 엶**: 고르지 않았다. `CurrencyManager`와 `UpgradeManager`가 이미 열고 있어, 같은 씬 전환 요청이 하나 더 늘어난다.
- **Consequences**
  - 좋은 점: 기존 두 매니저와 같은 모양이라 검수할 때 비교하기 쉽다.
  - 단점: 씬이 바뀌기 전 한 프레임 정도는 출석 창이 "받을 수 있음"으로 보일 수 있다. 저장되지 않으므로 기록에는 영향이 없다.

### ADR-5. "오늘"을 주는 방식

- 상태: 결정
- 관련: 출석 규칙 2, 이번 범위에서 막지 않는 것, 기술 결정 TODO 5, ADR-6
- **Context**
  - 오늘 날짜는 지금 기기 현지 시각이고, 나중에 서버가 날짜를 판정하도록 바꾼다.
  - 정의서는 "오늘"을 정하는 곳을 `AttendanceManager` 한 곳으로 모으고 도메인은 날짜를 인자로 받는다고 정했다.
- **Decision**
  - 4계층에 `IDateProvider { DateTime Today { get; } }`를 둔다.
  - 5계층에 기기 시계 구현 `DeviceDateProvider`(`DateTime.Now.Date`를 돌려줌)를 둔다.
  - `AttendanceManager`가 `OnAwake`에서 `new DeviceDateProvider()`로 직접 만든다. 매니저가 저장소 구현체를 직접 만드는 outgame.md 예외와 같은 방식이다.
  - 매니저는 동작할 때마다 `IDateProvider.Today`를 물어 엔티티 메서드에 넘긴다. 엔티티는 `IDateProvider`를 모르고 `DateTime`만 받는다.
- **Alternatives**
  - **매니저 안에서 `DateTime.Now.Date`를 바로 읽음**: 고르지 않았다. 가장 단순하지만 날짜 출처가 매니저 코드에 묻혀, Play에서 날짜를 바꿔 확인하거나 출처를 바꿀 때 매니저를 고쳐야 한다.
  - **엔티티가 `IDateProvider`를 받음**: 고르지 않았다. 모든 도메인 테스트에 가짜 구현이 필요해지고, 값을 인자로 받는 업그레이드 엔티티의 모양에서 벗어난다.
  - **서버 시각**: 이번 범위 밖이다. 서버 통신 코드가 없다.
- **Consequences**
  - 좋은 점: 날짜 출처가 한 곳이다. Play에서 가짜 구현으로 바꿔 끼우면 다음 날, 7일차 다음 날, 자정 경계를 기기 시계를 건드리지 않고 확인할 수 있다.
  - 좋은 점: 도메인 테스트는 `DateTime` 값만 넘기면 된다.
  - 단점: 인터페이스와 구현 파일이 하나씩 늘어난다. 날짜를 주는 구현이 저장 매체를 다루는 5계층에 들어가 계층의 뜻이 조금 넓어진다.
  - 단점: 서버 판정은 응답을 기다려야 하므로 `IDateProvider`를 바꾸는 것만으로는 끝나지 않는다. 그때는 수령 유스케이스를 서버 응답을 기다리게 바꾼다(ADR-6 참고).

### ADR-6. 파일, 폴더, 이름 구성 (전체 구조)

- 상태: 결정
- 관련: 「데이터 구조」·「저장」·「화면 흐름」 절 전체
- **Context**
  - 출석 기능을 만들 구조로 세 안을 비교했다.
    - A안(엔티티): `Upgrade`처럼 바뀌는 엔티티가 상태와 규칙을 든다.
    - B안(값 객체): `Currency`처럼 바뀌지 않는 기록을 수령마다 새로 만든다.
    - C안(서비스): `IAuthService`처럼 판정과 저장을 서비스 뒤에 숨긴다.
  - 우리는 업그레이드를 엔티티, 읽기 전용 인터페이스, 매니저, 유스케이스로 만들어 봤다. 받은 코드를 읽고 검수하려면 같은 모양이어야 한다.
- **Decision**
  - A안을 고른다. 업그레이드와 같은 모양으로, `Attendance` 엔티티가 받은 칸 수와 마지막 수령 날짜를 들고, 규칙 메서드는 오늘 날짜를 인자로 받는다. 오늘 날짜는 매니저가 `IDateProvider`에 물어서 넘긴다.
  - 파일 구성 (`Assets/01.Scripts/` 기준):

    | 계층 | 파일 | 하는 일 | 업그레이드에서 대응하는 것 |
    | --- | --- | --- | --- |
    | 4.Domain | `OutGame/Attendance/4.Domain/Attendance.cs` | 엔티티. 상태와 규칙 (ADR-1, ADR-2) | `Upgrade` |
    | 4.Domain | `OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs` | 읽기 전용 인터페이스 | `IReadOnlyUpgrade` |
    | 4.Domain | `OutGame/Attendance/4.Domain/AttendanceReward.cs` | `[Serializable]` 기획 값. 재화 종류와 금액 | `UpgradeSpec` |
    | 4.Domain | `OutGame/Attendance/4.Domain/AttendanceRewardTableSO.cs` | 보상 7칸을 담은 ScriptableObject | `UpgradeSpecTableSO` |
    | 4.Domain | `OutGame/Attendance/4.Domain/IAttendanceRepository.cs` | `Save(Attendance)`, `Attendance Load()` | `IUpgradeRepository` |
    | 4.Domain | `OutGame/Attendance/4.Domain/IDateProvider.cs` | 오늘 날짜 (ADR-5) | — |
    | 5.Repository | `OutGame/Attendance/5.Repository/PlayerPrefsAttendanceRepository.cs` | 키 두 개로 저장, 망가진 값 보정 | `PlayerPrefsUpgradeRepository` |
    | 5.Repository | `OutGame/Attendance/5.Repository/DeviceDateProvider.cs` | 기기 시계로 오늘 날짜 | — |
    | 3.Manager | `OutGame/Attendance/3.Manager/AttendanceManager.cs` | 상태를 들고 바꾸는 유일한 창구 | `UpgradeManager` |
    | 2.UseCase | `OutGame/Attendance/2.UseCase/ClaimAttendanceUseCase.cs` | 보상 더하기 → 수령 기록 | `PurchaseUpgradeUseCase` |
    | 1.UI | `UI/Attendance/UI_AttendancePopup.cs` | 출석 창 전체, 버튼, 메시지, 연출 | — |
    | 1.UI | `UI/Attendance/UI_AttendanceSlot.cs` | 칸 하나 (7개) | `UI_UpgradeItem` |
    | 1.UI | `UI/Attendance/UI_AttendanceButton.cs` | HUD 출석 버튼과 `RedDot` (ADR-3) | — |
    | 테스트 | `Tests/Editor/Attendance/AttendanceTests.cs` | 엔티티 규칙 EditMode 테스트 | `Tests/Editor/Upgrade/UpgradeTests.cs` |
    | 데이터 | `Assets/11.Data/AttendanceRewardTable.asset` | 보상 값 | `Assets/11.Data/UpgradeSpecTable.asset` |

  - `AttendanceManager`가 여는 것: `IReadOnlyAttendance Attendance`, `DateTime Today`(`IDateProvider`에 물음), `bool IsRewardTableValid`(ADR-9), `AttendanceReward GetReward(int day)`, `bool TryClaim()`, `void Save()`, `event Action OnAttendanceChanged`, `event Action OnTodayRefreshed`(ADR-3).
  - `ClaimAttendanceUseCase`: `CanExecute()`는 `IsRewardTableValid`와 `Attendance.CanClaim(Today)`를 함께 묻고, `Execute()`는 `CanExecute()`를 다시 확인한 뒤 `CurrencyManager.Add(보상)` → `AttendanceManager.TryClaim()` 순서로 부른다.
  - 기존 파일에서 바뀌는 곳: `SaveManager`가 `OnAttendanceChanged`를 구독하고 저장 경로를 하나로 합친다(ADR-7). GameScene의 `--- Manager ---` 아래에 `AttendanceManager`를 둔다.
- **Alternatives**
  - **B안 (값 객체)**: 고르지 않았다. 순수 값 계산이라 EditMode 테스트가 가장 쉽고 키 하나로 저장할 수 있지만, 업그레이드와 모양이 달라 받은 코드를 읽고 검수하는 비용이 든다. A안의 엔티티도 날짜를 인자로 받으므로 규칙 테스트의 쉬움은 거의 같다.
  - **C안 (서비스)**: 고르지 않았다. 저장을 `SaveManager`가 정한다는 outgame.md 규칙에서 벗어나고, 규칙이 PlayerPrefs를 쓰는 서비스 안에 있어 EditMode 테스트가 어렵다. 서버로 옮기기 쉽다는 장점은 기준이 아니다. 나중에 서버가 날짜를 판정하게 바꿀 때는 어느 안이든 수령 유스케이스를 서버 응답을 기다리게 바꿔야 하기 때문이다.
- **Consequences**
  - 좋은 점: 파일마다 업그레이드에 대응하는 파일이 있어, 나란히 놓고 읽고 검수할 수 있다.
  - 좋은 점: 출석 규칙이 모두 엔티티에 있어 `spec-fixed.md`의 테스트 목록을 EditMode로 확인할 수 있다.
  - 단점: 키 두 개를 따로 쓰므로, 두 키를 쓰는 사이에 앱이 꺼지면 반쪽 기록이 남는다. 규칙 10이 이를 망가진 기록으로 보고 0칸으로 되돌리므로 그 계정의 이번 바퀴 진행이 사라진다.
  - 단점: 엔티티가 바뀌는 객체라 매니저 안에서는 구체 타입으로 잘못 바꿀 수 있다. 바깥에는 `IReadOnlyAttendance`로만 넘겨 막는다.
  - 단점: 매니저와 UI의 동작(창 열기, `RedDot`, 앱 복귀 때 갱신 등)은 EditMode가 아니라 Play로 확인해야 한다.
  - 단점: 파일이 15개로, 세 안 중 가장 많다.

### ADR-7. 즉시 저장과 `SaveManager`의 dirty 표시의 관계

- 상태: 결정
- 관련: 저장, 기술 결정 TODO 6, ADR-3, ADR-6
- **Context**
  - 수령하면 5초 간격 저장을 기다리지 않고 바로 재화 → 출석 순서로 저장한다.
  - `SaveManager`는 재화나 업그레이드가 바뀌면 dirty 표시만 하고, 간격·백그라운드·종료 때 `SaveIfDirty()`로 `CurrencyManager.Save()`와 `UpgradeManager.Save()`를 부른다.
  - 즉시 저장을 따로 두면 저장 경로가 둘이 되어, dirty 표시를 끌지와 업그레이드를 함께 저장할지가 어긋날 수 있다.
- **Decision**
  - `AttendanceManager.Save()`를 `UpgradeManager.Save()`와 같은 모양으로 둔다. 언제 부를지는 `SaveManager`가 정한다.
  - `SaveManager`의 저장 경로를 `SaveAll()` 하나로 합친다. 순서는 **재화 → 출석 → 업그레이드**이고, 저장한 뒤 dirty 표시를 끈다.
    - `SaveIfDirty()`(간격·백그라운드·종료)는 dirty일 때 `SaveAll()`을 부른다.
    - `OnAttendanceChanged`를 받으면 dirty와 상관없이 바로 `SaveAll()`을 부른다.
  - `SaveManager`가 `OnEnable`에서 `OnAttendanceChanged`를 구독하고 `OnDisable`에서 있을 때만 해제한다(기존 방식). `OnTodayRefreshed`(ADR-3)는 구독하지 않는다.
  - 저장 간격 타이머는 건드리지 않는다. 즉시 저장 뒤 다음 간격이 와도 dirty가 꺼져 있으므로 다시 쓰지 않는다.
- **Alternatives**
  - **재화와 출석만 즉시 저장하고 dirty 표시는 그대로 둠**: 고르지 않았다. 업그레이드가 다음 간격까지 기다리는 것은 괜찮지만, 다음 간격에 재화를 한 번 더 쓰게 되고 저장 경로가 둘로 나뉜다.
  - **재화와 출석만 즉시 저장하고 dirty 표시를 끔**: 고르지 않았다. 수령 직전에 산 업그레이드가 dirty와 함께 지워져 다음 변경까지 저장되지 않는다.
  - **`AttendanceManager`가 수령 안에서 스스로 저장**: 고르지 않았다. 언제 저장할지는 `SaveManager`가 정한다는 outgame.md 규칙에 어긋나고, 재화 저장과의 순서를 출석 매니저가 보장할 수 없다.
  - **dirty 표시만 하고 5초 간격 저장에 맡김**: 고르지 않았다. 정의서의 즉시 저장 결정에 어긋나고, 그 사이에 앱이 꺼지면 같은 날 다시 받을 수 있다.
- **Consequences**
  - 좋은 점: 저장 경로가 하나라 언제 무엇이 어떤 순서로 저장되는지 한 메서드만 보면 된다. dirty를 꺼도 잃는 변경이 없다.
  - 좋은 점: 재화를 출석보다 먼저 저장하므로, 그 사이에 꺼져도 "보상을 잃음"은 없다.
  - 단점: 수령할 때마다 업그레이드도 함께 저장한다. 키 몇 개라 비용은 작지만, 바뀌지 않은 값을 쓴다.
  - 단점: `SaveManager`가 출석 매니저까지 알게 되고, 기존 `SaveIfDirty()`도 고쳐야 하므로 업그레이드·재화 저장 동작을 다시 확인해야 한다(Play로 확인).
  - 정의서 변경: 「저장」 절에 전체 저장과 dirty 끄기를 적는다.

### ADR-8. `Confetti`의 "방금 받음" 상태를 누가 들지

- 상태: 결정
- 관련: 연출 오브젝트, 기술 결정 TODO 7, ADR-6
- **Context**
  - `Confetti`는 방금 받았을 때만 켜고, 오늘 이미 받은 상태로 다시 열면 꺼져 있어야 한다.
  - 이 상태는 저장하지 않는 화면 상태다. 엔티티의 "오늘 받았음"과는 뜻이 다르다.
- **Decision**
  - `UI_AttendancePopup`이 `private bool _justClaimed`를 든다.
  - `ClaimAttendanceUseCase.Execute()`가 `true`를 돌려주면 켜고, `OnDisable`(창을 닫을 때)에서 끈다.
  - 매니저와 엔티티는 이 상태를 모른다.
- **Alternatives**
  - **매니저가 "방금 받음"을 들거나 이벤트 인자로 넘김**: 고르지 않았다. 화면에만 필요한 상태를 매니저가 들게 되어, 매니저는 UI를 모른다는 규칙에 어긋난다.
  - **`LastClaimDate`가 오늘인지로 판정**: 고르지 않았다. 오늘 이미 받은 상태로 다시 열어도 `Confetti`가 켜져 정의서와 다르다.
- **Consequences**
  - 좋은 점: 화면 상태가 화면 스크립트 안에 있어 계층 규칙을 지킨다.
  - 단점: 창이 닫히면 상태가 사라진다. 의도한 동작이지만, 이 상태는 EditMode로 확인하지 않고 Play로 확인한다.

### ADR-9. 보상 표 검사 위치와 실패 시 동작

- 상태: 결정
- 관련: 보상, 기술 결정 TODO 8, ADR-3, ADR-6
- **Context**
  - 정의서는 보상 표의 칸 수가 7이 아니거나 금액이 0 이하이면 시작할 때 오류 로그를 남긴다고 정했다.
  - `UpgradeManager`는 테이블이 없거나 종류가 빠지면 `OnAwake`에서 예외를 던진다.
  - 보상 표는 기획자가 인스펙터에서 고치는 값이다. 칸 수가 7보다 적은 표로 수령하면 `GetReward(day)`가 범위를 벗어나 예외가 나고, 금액이 0이면 빈 보상을 받은 것으로 기록된다.
- **Decision**
  - `AttendanceManager.OnAwake`에서 검사한다(`UpgradeManager`와 같은 자리).
  - 보상 표가 연결되지 않았으면 `UpgradeManager`처럼 `InvalidOperationException`을 던진다. 씬 구성 실수이므로 바로 드러나게 한다.
  - 칸 수가 `Attendance.DaysPerCycle`과 다르거나 금액이 0 이하인 칸이 있으면 정의서대로 `Debug.LogError`로 무엇이 틀렸는지 남기고, `IsRewardTableValid`를 `false`로 둔다.
  - `IsRewardTableValid`가 `false`이면 수령을 막는다.
    - `ClaimAttendanceUseCase.CanExecute()`가 `false`를 돌려주므로 `ClaimButton`이 꺼지고 `RedDot`이 켜지지 않는다.
    - `AttendanceManager.TryClaim()`도 `false`를 돌려준다.
    - 출석 창의 `MessageText`에 "출석 보상을 불러오지 못했습니다."를 보인다. 보상이 없는 칸은 `Amount`를 비우고 `Coin`을 끈다.
  - 나머지 게임(클릭, 업그레이드, 재화)은 그대로 동작한다.
- **Alternatives**
  - **모든 실패에 예외를 던짐 (`UpgradeManager`와 같게)**: 고르지 않았다. 기획자의 값 실수 하나로 `AttendanceManager` 초기화가 멈추고, 이 매니저를 구독하는 `SaveManager`와 UI까지 영향을 받는다. 정의서도 로그로 정했다.
  - **로그만 남기고 수령은 막지 않음**: 고르지 않았다. 칸 수가 모자라면 수령할 때 예외가 나고, 금액 0이면 빈 보상으로 칸이 넘어가 플레이어가 손해를 본다.
  - **`OnValidate`로 에디터에서만 검사**: 고르지 않았다. 빌드에서는 검사하지 않고, 업그레이드에 없는 방식이다. 나중에 함께 두는 것은 막지 않는다.
- **Consequences**
  - 좋은 점: 표가 잘못돼도 게임은 멈추지 않고, 플레이어가 잘못된 보상을 받는 일이 없다. 잘못된 표로 수령이 막혀 있는 동안에는 출석 기록도 바뀌지 않으므로, 표를 고치면 그대로 이어서 받는다.
  - 좋은 점: 검사 위치가 업그레이드와 같아 찾기 쉽다.
  - 단점: 표가 없을 때는 예외, 내용이 틀렸을 때는 로그와 수령 막기로 실패 방식이 둘로 나뉜다.
  - 단점: 정의서에 없던 안내 문구가 하나 늘고, 출석 창에 "표가 잘못됨" 상태를 그리는 분기가 생긴다. 이 분기는 Play로 확인한다.
  - 정의서 변경: 「보상」 절에 수령 막기와 안내 문구를 더한다.

## 4. Out of Scope

- 연속 출석과 끊김 리셋
- 서버 시각 판정과 기기 시계 조작 방지 (나중에 서버가 날짜를 판정하도록 옮긴다)
- 서버 저장과 저장의 완전한 원자성
- 게임 시작 시 출석 창 자동 열기
- 열린 창의 자정 실시간 갱신
- 트윈·사운드·재화 비행 연출
- 칸마다 다른 수령 버튼 (프리팹의 `ClaimButton` 하나만 쓴다)

## 5. 용어 정의

| 용어 | 뜻 | 코드 이름 |
| --- | --- | --- |
| 출석 | 하루에 한 번 보상을 받는 기능 전체 | `Attendance`(도메인), `AttendanceManager` |
| 칸 / 일차 | 출석 창의 1~7번 자리. 칸마다 보상이 하나 있다 | 프리팹 `Slot1`~`Slot7` |
| 바퀴 | 1일차부터 7일차까지 한 번 도는 단위 | — |
| 수령 | 「보상 수령」을 눌러 오늘 칸의 보상을 받는 것 | `Claim` |
| 저장된 받은 칸 수 | 마지막 수령까지 이번 바퀴에서 받은 칸의 수. 0~7. 수령할 때만 바뀐다 | `ClaimedCount` |
| 오늘 기준 받은 칸 수 | 오늘 날짜로 바퀴 리셋을 적용해 계산한 값. 0~7. 화면과 판정은 이 값을 쓴다 | `GetClaimedCountOn(today)` (ADR-1) |
| 마지막 수령 날짜 | 마지막으로 보상을 받은 날짜. 받은 적이 없으면 없음 | `LastClaimDate` |
| 출석 기록 | 저장된 받은 칸 수와 마지막 수령 날짜의 묶음 | — |
| 오늘 | 기기 현지 시각의 날짜(시각은 버린다) | `IDateProvider.Today` (ADR-5) |
| 받을 수 있음 | 오늘 아직 보상을 받지 않은 상태 | `CanClaim` |
| 오늘 칸 | 받을 수 있을 때 이번에 받을 칸. 오늘 기준 받은 칸 수 + 1번째 칸. 1~7 | — |
| 출석 보상 | 칸 하나의 보상. 재화 종류와 금액 | `AttendanceReward` |
| 출석 보상 표 | 7칸의 보상 목록을 담은 데이터 에셋 | `AttendanceRewardTableSO` |
| 출석 수령 시나리오 | 출석 기록과 재화를 함께 바꾸는 한 가지 일 | `ClaimAttendanceUseCase` |
