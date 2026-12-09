# 피버 모드 태스크 분해

- 기준 문서: [`prd.md`](prd.md), [`spec-fixed.md`](spec-fixed.md)
- 원칙: 수직 슬라이싱. 태스크 하나를 끝내면 데이터 → 도메인 → 매니저 → 화면까지 이어져, Play에서 보여 줄 수 있는 동작이 하나 생긴다.
- 순서: 뒤 태스크는 앞 태스크의 결과를 쓴다. 위에서부터 차례로 진행한다.

## 태스크 목록

| # | 제목 | 보여 줄 수 있는 동작 | 쓰는 앞 태스크 | 관련 |
| --- | --- | --- | --- | --- |
| 1 | 직접 누름으로 게이지 채우기 | 카피바라를 누를 때마다 `Fill`과 `Percent`가 2%씩 오르고 100%에서 멈춘다 | — | US-1, ADR-1·2·5·7 |
| 2 | 피버 시작과 대미지 두 배 | 50번째 누름 뒤 「FEVER MODE」 배너가 켜지고, 그 뒤 직접 누름과 자동 공격의 대미지가 두 배다 | 1 | US-2, US-3, ADR-3 |
| 3 | 피버 끝과 다시 충전 | 7초 뒤 배너가 꺼지고 게이지가 0%가 되며, 다시 누르면 처음부터 찬다 | 2 | US-4, ADR-4·5 |
| 4 | 피버 기획 값 검사 | 기획 값이 조건을 벗어나면 Play를 시작할 때 무엇이 잘못됐는지 오류가 보인다 | 1 | US-5, ADR-6 |
| 5 | 피버 중 붉은 화면과 줄어드는 게이지 | 피버 중 화면이 붉어지고, 게이지가 7초 동안 줄어들며 `Percent`가 "MAX!"다 | 3 | US-6, ADR-8 |

## 모든 태스크에 공통인 완료 조건

- `dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/`가 통과한다.
- Unity Console에 컴파일 오류가 없다.
- `4.Domain`을 고친 태스크는 EditMode 테스트가 모두 통과한다. 실패하면 테스트를 고치지 않고 어떤 테스트가 왜 실패했는지 알린다.
- 클래스 위 한 줄, 메서드 안 단계마다 한 줄 한국어 주석을 단다.
- 씬·프리팹 수정은 Unity Editor(또는 `AssetDatabase` API)로 하고, 요청과 무관한 씬·에셋 자동 수정은 커밋에 섞지 않는다.

---

## 태스크 1. 직접 누름으로 게이지 채우기

### 설명

카피바라를 직접 누를 때마다 피버 게이지가 찬다. 아직 피버는 시작하지 않으므로 게이지는 100%에서 멈춘다. 저장하지 않으므로 Play를 다시 시작하면 0%로 돌아간다.

- 4.Domain (`OutGame/Fever/4.Domain/`):
  - `FeverSpec`(`[Serializable]`): `int RequiredClicks`, `float Duration`, `double Multiplier`. 테스트에서 만들 수 있게 값을 받는 생성자를 둔다.
  - `FeverSpecSO`: `FeverSpec` 하나를 담는다.
  - `Fever` 엔티티와 `IReadOnlyFever`(ADR-1): 생성자 `Fever(FeverSpec spec)`(충전 0으로 시작), `ChargeCount`, `ChargeRatio`, `ChargePercent`(버림), `Charge()`.
  - 이번 태스크의 `Charge()`는 충전 횟수를 1 늘리되 필요 누름 수를 넘지 않는다. 피버 시작(`IsActive`, `RemainingTime`, `DamageMultiplier`)은 태스크 2에서 넣는다.
  - 생성자의 기획 값 검사는 넣지 않는다. 태스크 4에서 넣는다.
- 데이터: `Assets/11.Data/FeverSpec.asset`. 필요 누름 수 50, 지속 시간 7, 배율 2.
- 3.Manager: `FeverManager`(`SingletonBehaviour<FeverManager>`). `[SerializeField] private FeverSpecSO _spec`, `IReadOnlyFever Fever`, `Charge()`, `event Action OnFeverChanged`(ADR-5). `Charge()`는 `_fever.Charge()` 뒤에 언제나 알린다. `_spec`이 연결되지 않았으면 `InvalidOperationException`(ADR-6). GameScene의 `--- Manager ---` 아래에 둔다.
- InGame: `Clicker.HandleClick`이 카피바라를 맞힌 분기에서 `capybara.Hit(clickInfo)` 뒤에 `FeverManager.Instance.Charge()`를 부른다(ADR-2). `AutoClicker`는 고치지 않는다.
- 1.UI: `UI_FeverGauge`(`UI/Fever/`). 프리팹 루트에 붙이고 `Fill`(Image), `Percent`(TextMeshProUGUI), `Banner`(GameObject)를 연결한다. `OnEnable`에서 `OnFeverChanged`를 구독하고 바로 그리며, `OnDisable`에서 해제한다. `Fill.fillAmount = ChargeRatio`, `Percent`는 "n%". `Banner`는 이번 태스크에서 늘 끈다.
- 프리팹: `UI_FeverGauge`를 `HUD.prefab` 안에 넣고, GameScene에 따로 놓인 인스턴스를 정리한다(ADR-7).

### 완료 조건

**EditMode 테스트로 확인** (`Assets/01.Scripts/Tests/Editor/Fever/FeverTests.cs`)

- Given 필요 누름 수 50, 지속 시간 7, 배율 2인 기획 값으로 새 `Fever`를 만들었을 때
  When 아무것도 하지 않으면
  Then 충전 횟수 0, 충전 비율 0, 충전 퍼센트 0이다.
- Given 새 `Fever`(필요 누름 수 50)일 때
  When 1번 충전하면
  Then 충전 횟수 1, 충전 비율 0.02, 충전 퍼센트 2다.
- Given 새 `Fever`(필요 누름 수 50)일 때
  When 49번 충전하면
  Then 충전 퍼센트 98이다.
- Given 새 `Fever`(필요 누름 수 50)일 때
  When 60번 충전하면
  Then 충전 횟수는 50, 충전 퍼센트는 100이다 (넘지 않음).
- Given 필요 누름 수 30인 `Fever`일 때
  When 1번 충전하면
  Then 충전 퍼센트는 3이다 (3.33을 버림).

**Play로 확인**

- Given GameScene에 들어왔을 때
  When 아무것도 누르지 않으면
  Then 화면의 피버 게이지가 비어 있고 `Percent`가 "0%", 「FEVER MODE」 배너는 보이지 않는다.
- Given 게이지가 0%일 때
  When 카피바라를 5번 누르면
  Then `Fill`이 10%만큼 차고 `Percent`가 "10%"다.
- Given 게이지가 0%일 때
  When 카피바라를 누르지 않고 오리의 자동 공격만 10초 동안 지켜보면
  Then 게이지는 "0%" 그대로다.
- Given 게이지가 0%일 때
  When 카피바라 밖의 빈 곳을 5번 누르면
  Then 게이지는 "0%" 그대로다.
- Given 게이지가 "98%"일 때
  When 카피바라를 3번 더 누르면
  Then `Percent`가 "100%"에서 멈추고 `Fill`이 가득 차 있다.
- Given 게이지가 "40%"일 때
  When Play를 멈췄다가 다시 시작하면
  Then 게이지가 "0%"다.
- Given `HUD.prefab`을 열었을 때
  When Hierarchy를 보면
  Then `UI_FeverGauge`가 HUD 안에 있고, GameScene에는 `UI_FeverGauge`가 하나만 있다.
- Given `FeverManager`에 `FeverSpecSO`를 연결하지 않았을 때
  When Play를 시작하면
  Then Console에 `InvalidOperationException`이 보인다.

---

## 태스크 2. 피버 시작과 대미지 두 배

### 설명

게이지가 가득 차면 피버가 시작되어 배너가 켜지고, 직접 누름과 자동 공격의 대미지가 두 배가 된다. 아직 피버는 끝나지 않으므로 Play를 다시 시작할 때까지 피버가 이어진다.

- 4.Domain: `Fever`에 `RemainingTime`, `IsActive`(`RemainingTime > 0`), `DamageMultiplier`(피버 중이면 `Multiplier`, 아니면 1)를 더한다.
  - `Charge()`: 충전 횟수가 필요 누름 수에 닿으면 `RemainingTime`을 `Duration`으로 둔다. 피버 중에는 충전 횟수와 남은 시간을 바꾸지 않는다.
  - 시간 감소(`Tick`)는 태스크 3에서 넣는다.
- 3.Manager: `FeverManager`에 `double DamageMultiplier`를 연다.
- InGame (ADR-3):
  - `Clicker`: `ClickInfo`의 대미지를 `UpgradeManager.Instance.ClickPower * FeverManager.Instance.DamageMultiplier`로 만든다. 순서는 ① `ClickInfo` 만들기 → ② `capybara.Hit` → ③ `FeverManager.Instance.Charge()`.
  - `AutoClicker`: 대미지를 `UpgradeManager.Instance.AutoPower * FeverManager.Instance.DamageMultiplier`로 만든다.
- 1.UI: `UI_FeverGauge`가 `IsActive`이면 `Banner`를 켜고 아니면 끈다.

### 완료 조건

**EditMode 테스트로 확인** (`Assets/01.Scripts/Tests/Editor/Fever/FeverTests.cs`)

- Given 필요 누름 수 50, 지속 시간 7, 배율 2인 새 `Fever`일 때
  When 아무것도 하지 않으면
  Then 피버 중이 아니고, 남은 피버 시간 0, 대미지 배율 1이다.
- Given 새 `Fever`일 때
  When 49번 충전하면
  Then 피버 중이 아니고 대미지 배율 1이다.
- Given 새 `Fever`일 때
  When 50번 충전하면
  Then 피버 중이고, 충전 퍼센트 100, 남은 피버 시간 7, 대미지 배율 2다.
- Given 50번 충전해 피버 중인 `Fever`일 때
  When 1번 더 충전하면
  Then 충전 횟수 50, 남은 피버 시간 7 그대로다.

**Play로 확인**

- Given 게이지가 "98%"이고 클릭 파워가 1일 때
  When 카피바라를 1번 누르면
  Then 대미지 플로터가 "1"을 띄우고 골드가 1 늘며, 그 뒤 `Percent`가 "100%"가 되고 「FEVER MODE」 배너가 켜진다 (50번째 누름은 보통 대미지).
- Given 피버 중이고 클릭 파워가 1일 때
  When 카피바라를 1번 누르면
  Then 대미지 플로터가 "2"를 띄우고 골드가 2 늘며, 게이지는 "100%" 그대로다.
- Given 피버 중이고 자동 파워가 1일 때
  When 오리의 자동 공격이 1번 들어가면
  Then 대미지 플로터가 "2"를 띄우고 골드가 2 는다.
- Given 피버가 아니고 자동 파워가 1일 때
  When 오리의 자동 공격이 1번 들어가면
  Then 대미지 플로터가 "1"을 띄운다.
- Given 피버 중이고 클릭 파워가 1일 때
  When 클릭 파워를 2로 올리는 업그레이드를 산 뒤 카피바라를 누르면
  Then 대미지 플로터가 "4"를 띄운다.

---

## 태스크 3. 피버 끝과 다시 충전

### 설명

피버가 7초 동안 이어진 뒤 끝나고, 게이지가 비어 다시 충전할 수 있다.

- 4.Domain: `Fever`에 `void Tick(float deltaTime)`을 더한다(ADR-4).
  - 피버가 아니면 아무것도 하지 않는다.
  - 피버 중이면 `RemainingTime`에서 `deltaTime`을 빼고, 0 이하가 되면 `RemainingTime`을 0, 충전 횟수를 0으로 만든다. 넘친 시간은 버린다.
- 3.Manager: `FeverManager`의 `private void Update()`가 `Tick` 전후의 `IsActive`를 비교해 두고 `_fever.Tick(Time.deltaTime)`을 부른 뒤, 달라졌으면 `OnFeverChanged`를 알린다(ADR-5).
- 1.UI: 고치지 않는다. 태스크 1·2의 `UI_FeverGauge`가 이벤트를 받아 0%와 배너 끔을 그린다.

### 완료 조건

**EditMode 테스트로 확인** (`Assets/01.Scripts/Tests/Editor/Fever/FeverTests.cs`)

- Given 필요 누름 수 50, 지속 시간 7, 배율 2인 `Fever`를 50번 충전해 피버 중일 때
  When 6.9초가 지나면(`Tick(6.9f)`)
  Then 아직 피버 중이고 대미지 배율 2다.
- Given 피버 중인 `Fever`일 때
  When 7초가 지나면(`Tick(7f)`)
  Then 피버가 끝나고, 충전 횟수 0, 충전 퍼센트 0, 남은 피버 시간 0, 대미지 배율 1이다.
- Given 피버 중인 `Fever`일 때
  When 한 번에 10초가 지나면(`Tick(10f)`)
  Then 피버가 끝나고 충전 횟수 0, 남은 피버 시간 0이다 (넘친 3초는 버림).
- Given 20번 충전해 피버가 아닌 `Fever`일 때
  When 5초가 지나면(`Tick(5f)`)
  Then 충전 횟수 20, 남은 피버 시간 0 그대로다.
- Given 피버가 7초 지나 끝난 `Fever`일 때
  When 다시 50번 충전하면
  Then 다시 피버 중이고 남은 피버 시간 7이다.

**Play로 확인**

- Given 피버가 방금 시작됐을 때
  When 손을 떼고 7초를 기다리면
  Then 「FEVER MODE」 배너가 꺼지고 게이지가 "0%"가 된다.
- Given 피버가 끝난 직후이고 클릭 파워가 1일 때
  When 카피바라를 1번 누르면
  Then 대미지 플로터가 "1"을 띄우고 게이지가 "2%"가 된다.
- Given 피버 중일 때
  When 피버가 끝날 때까지 카피바라를 계속 누르면
  Then 피버 동안은 게이지가 "100%"이고, 끝난 다음 누름부터 "2%"에서 다시 찬다.
- Given 피버 중일 때
  When 에디터의 일시 정지 버튼으로 10초 동안 멈췄다가 다시 진행하면
  Then 멈춘 동안의 시간은 세지 않아 피버가 이어지고, 남은 만큼 지난 뒤 끝난다.

---

## 태스크 4. 피버 기획 값 검사

### 설명

기획 값이 조건을 벗어나면 Play를 시작할 때 어느 값이 잘못됐는지 오류로 알린다(ADR-6).

- 4.Domain: `Fever(FeverSpec spec)` 생성자가 필요 누름 수 1 이상, 지속 시간 0 초과, 배율 1 이상을 검사하고, 벗어나면 어느 값이 잘못됐는지 적은 `ArgumentException`을 던진다.
- 3.Manager: 고치지 않는다. `FeverManager.OnAwake`는 예외를 잡지 않는다.
- 태스크 1에서 넣지 않은 까닭: 태스크 1의 기획 값은 늘 올바른 50·7·2라서 화면에 드러날 동작이 없다. 이 태스크에서 잘못된 값의 화면 동작(Console 오류)과 함께 넣는다.

### 완료 조건

**EditMode 테스트로 확인** (`Assets/01.Scripts/Tests/Editor/Fever/FeverTests.cs`)

- Given 필요 누름 수 0, 지속 시간 7, 배율 2인 기획 값일 때
  When `Fever`를 만들면
  Then `ArgumentException`이 난다.
- Given 필요 누름 수 50, 지속 시간 0, 배율 2인 기획 값일 때
  When `Fever`를 만들면
  Then `ArgumentException`이 난다.
- Given 필요 누름 수 50, 지속 시간 7, 배율 0.5인 기획 값일 때
  When `Fever`를 만들면
  Then `ArgumentException`이 난다.
- Given 필요 누름 수 1, 지속 시간 0.1, 배율 1인 기획 값일 때 (조건의 경계)
  When `Fever`를 만들면
  Then 예외 없이 만들어진다.

**Play로 확인**

- Given `FeverSpec.asset`의 필요 누름 수를 0으로 바꿨을 때
  When Play를 시작하면
  Then Console에 필요 누름 수가 잘못됐다는 `ArgumentException`이 보인다.
- Given `FeverSpec.asset`의 필요 누름 수를 0으로 바꾸고 Play를 시작했을 때
  When 카피바라를 누르면
  Then 골드가 늘지 않고 Console에 오류가 더 쌓인다 (기획 값을 고칠 때까지 게임을 할 수 없음, ADR-6).
- Given `FeverSpec.asset`의 필요 누름 수를 10으로 바꿨을 때
  When Play에서 카피바라를 10번 누르면
  Then 「FEVER MODE」 배너가 켜진다.

---

## 태스크 5. 피버 중 붉은 화면과 줄어드는 게이지

### 설명

피버 중에는 화면이 반투명하게 붉어지고, 게이지가 남은 피버 시간만큼 줄어들며, `Percent`가 "MAX!"를 보인다(ADR-8). 태스크 2·3의 Play 확인 중 "피버 중 게이지 100%"는 이 태스크부터 "MAX!"와 줄어드는 게이지로 바뀐다.

- 4.Domain: `IReadOnlyFever`와 `Fever`에 `float RemainingRatio`(남은 피버 시간 ÷ 피버 지속 시간, 피버가 아니면 0)를 더한다. 충전 규칙과 `ChargeRatio`·`ChargePercent`는 바꾸지 않는다.
- 3.Manager: `FeverManager.Update`가 `Tick` 뒤에 피버 중이거나 `IsActive`가 바뀌었으면 `OnFeverChanged`를 알린다. 피버가 아닐 때는 알리지 않는다.
- 1.UI: `UI_FeverGauge`에 `[SerializeField] private GameObject _screenTint`, `Sprite _normalFillSprite`, `Sprite _feverFillSprite`를 더한다. `Refresh`는
  - 피버 중: `Fill.sprite = _feverFillSprite`, `Fill.fillAmount = RemainingRatio`, `Percent`는 "MAX!", `_screenTint` 켬
  - 피버가 아님: `Fill.sprite = _normalFillSprite`, 지금처럼 `ChargeRatio`와 "n%", `_screenTint` 끔
- 프리팹 (Unity Editor로 고친다):
  - `HUD.prefab` 루트의 첫 자식으로 `FeverTint`(Image)를 더한다. 화면 전체에 늘이고(앵커 0~1, 여백 0), 색 빨강(255, 0, 0)·알파 0.25, `Raycast Target` 끔, 처음에는 꺼 둔다.
  - `HUD.prefab` 안의 `UI_FeverGauge` 인스턴스의 `_screenTint`에 `FeverTint`를 연결한다.
  - `UI_FeverGauge.prefab`의 `_normalFillSprite`에 `Assets/03_Sprite/UI/Main/Main_FeverGaugeFill.png`(초록), `_feverFillSprite`에 `FeverGaugeFill_Fever.png`(주황→노랑 그라데이션)를 연결한다.
- 넣지 않는 것: 남은 시간 숫자 표시, 트윈, 사운드, 피버가 아닐 때 충전이 줄어드는 감소.

### 완료 조건

**EditMode 테스트로 확인** (`Assets/01.Scripts/Tests/Editor/Fever/FeverTests.cs`)

- Given 필요 누름 수 50, 지속 시간 7, 배율 2인 새 `Fever`일 때
  When 아무것도 하지 않으면
  Then 남은 시간 비율 0이다.
- Given 새 `Fever`일 때
  When 50번 충전하면
  Then 남은 시간 비율 1이다.
- Given 50번 충전해 피버 중인 `Fever`일 때
  When 3.5초가 지나면(`Tick(3.5f)`)
  Then 남은 시간 비율 0.5다.
- Given 50번 충전해 피버 중인 `Fever`일 때
  When 7초가 지나면(`Tick(7f)`)
  Then 남은 시간 비율 0이다.

**Play로 확인**

- Given 피버가 아닐 때
  When 화면을 보면
  Then 게임 화면이 원래 색이고, `Percent`는 "n%"다.
- Given 게이지가 "98%"일 때
  When 카피바라를 1번 누르면
  Then 화면이 반투명하게 붉어지고, `Fill`이 주황 그라데이션 막대로 바뀌어 가득 차고, `Percent`가 "MAX!"가 되며 「FEVER MODE」 배너가 켜진다.
- Given 피버가 방금 시작됐을 때
  When 7초 동안 지켜보면
  Then `Fill`이 끊김 없이 줄어들어 3.5초쯤 절반이 되고, 그동안 `Percent`는 "MAX!" 그대로다.
- Given 피버가 방금 시작됐을 때
  When 7초가 지나면
  Then 붉은 막이 꺼지고, 배너가 꺼지며, `Percent`가 "0%", `Fill`이 비어 있다. 다시 누르면 초록 막대로 찬다.
- Given 피버 중일 때
  When HUD의 출석 버튼과 카피바라를 누르면
  Then 붉은 막에 막히지 않고 둘 다 눌린다. HUD의 버튼과 글자는 붉은 막 위에 보인다.

---

## 수직 슬라이싱 점검

기준: "이 태스크만 끝내도 화면에서 보여 줄 수 있는 동작이 있는가?"

| # | 보여 줄 수 있는 동작 | 판정 |
| --- | --- | --- |
| 1 | 카피바라를 누르면 게이지가 2%씩 오르고 100%에서 멈춘다 | 고침: 생성자의 기획 값 검사는 이 태스크에서 화면에 드러나지 않는 도메인 작업이라 태스크 4로 옮겼다 |
| 2 | 50번째 누름 뒤 배너가 켜지고 대미지가 두 배다 | 통과 |
| 3 | 7초 뒤 배너가 꺼지고 게이지가 0%에서 다시 찬다 | 통과: 화면 스크립트는 고치지 않지만 태스크 1·2의 화면에 그대로 드러난다 |
| 4 | 잘못된 기획 값이면 Play 시작 때 Console에 오류가 보인다 | 통과: 생성자 검사가 잘못된 값의 화면 동작과 함께 들어왔다 |
| 5 | 피버 중 화면이 붉고, 게이지가 줄어들며 "MAX!"가 보인다 | 통과 |
