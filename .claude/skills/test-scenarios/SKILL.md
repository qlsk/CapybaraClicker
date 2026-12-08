---
name: test-scenarios
description: issues.md의 이슈 하나를 구현하기 전에 시그니처를 먼저 정하고, 완료 조건으로 정상·경계·예외 테스트 시나리오를 뽑아 issue-{N}.md에 적는다. 예: /test-scenarios 1, 이슈 2 테스트 시나리오 뽑아 줘
argument-hint: "<이슈 번호> [기능 폴더 이름]"
---

# test-scenarios

이슈 하나를 구현하기 전에 **시그니처**를 정하고, 완료 조건에서 **테스트 시나리오**를 뽑는다. 다음 단계에서 이 시나리오를 실패하는 테스트로 바꾼다.

이 Skill은 구현 코드도 테스트 코드도 쓰지 않는다. 쓰는 파일은 `docs/features/{기능}/issue-{N}.md` 하나뿐이다.

## 입력

`$ARGUMENTS`

- 첫 값은 이슈 번호 `{N}`이다. 예: `/test-scenarios 1`
- 둘째 값이 있으면 기능 폴더 이름 `{기능}`이다. 예: `/test-scenarios 2 attendance`
- 기능 폴더 이름이 없으면 `Docs/features/*/issues.md`를 찾는다.
  - 하나뿐이면 그 기능을 쓴다.
  - 여럿이면 **멈추고** 어느 기능인지 묻는다.
  - 없으면 멈추고 알린다. 이슈가 없으면 먼저 `feature-planner` Skill로 기획해야 한다.
- 이슈 번호가 없거나 `issues.md`에 그 이슈가 없으면 멈추고, 있는 이슈 목록(번호와 제목)을 보이며 다시 묻는다.

문서 폴더는 저장소에 `Docs/`(대문자 D)로 올라가 있다. 파일은 기존 `Docs/features/{기능}/` 아래에 만든다.

## 원칙

- **멈추는 곳 두 곳**: 시그니처 승인(단계 2), 시나리오 승인(단계 7). 승인 전에는 다음 단계로 넘어가지 않는다.
- 구현 코드와 테스트 코드를 쓰지 않는다. 시그니처는 선언만 적는다(본문 `{ ... }` 없음).
- `.cs`, 씬, 프리팹, 에셋을 만들거나 고치지 않는다.
- 이 이슈의 범위만 다룬다. `issues.md`가 "이번 이슈에서 넣지 않는다"고 한 동작은 시그니처에도 시나리오에도 넣지 않는다.
- 커밋은 사람이 요청할 때만 한다(타입 `docs`, scope 없음, 본문 필수).

## 단계 1. 읽고 시그니처 정하기

### 읽을 것

- `Docs/features/{기능}/issues.md`의 이슈 `{N}`: 설명, 완료 조건(EditMode / Play), 「모든 이슈에 공통인 완료 조건」
- 앞 이슈의 `issue-*.md`가 있으면 모두: 이미 정한 시그니처를 이어 쓴다
- `Docs/features/{기능}/prd.md`: 3장 ADR(특히 파일 구성 ADR과 멤버 이름을 정한 ADR), 5장 용어 정의, 「정의서와 다른 곳」
- `Docs/features/{기능}/spec-fixed.md`: 규칙 번호, 엣지 케이스
- `CLAUDE.md` 「코드 규칙」, `.claude/rules/outgame.md`(또는 `ingame.md`)
- 지금 코드: 따라 할 기존 패턴과, 이 기능에서 이미 만들어진 파일
  - `Assets/01.Scripts/OutGame/Upgrade/4.Domain/Upgrade.cs` (엔티티: 생성자 검사, `Try…` 상태 변경, `IEquatable`)
  - `IReadOnlyUpgrade.cs` (읽기 전용 인터페이스: 바꾸는 메서드를 빼고 연다)
  - `UpgradeSpec.cs`, `UpgradeSpecTableSO.cs` (`[Serializable]` 기획 값과 `[SerializeField] private List<…>` + `IReadOnlyList<…>` 테이블)
  - `IUpgradeRepository.cs`, `PlayerPrefsUpgradeRepository.cs`, `UpgradeManager.cs`, `PurchaseUpgradeUseCase.cs`
  - `Assets/01.Scripts/OutGame/Currency/4.Domain/Currency.cs` (값 객체)
  - `Assets/01.Scripts/Tests/Editor/` (기존 EditMode 테스트의 폴더와 이름)

### 정할 것

이슈 설명에 나온 클래스마다 아래를 정한다.

- **파일 자리**: `Assets/01.Scripts/...` 전체 경로. prd.md 파일 구성 ADR의 표를 따른다.
- **종류**: 클래스 / `readonly struct` / 인터페이스 / `[Serializable]` 기획 값 / ScriptableObject / `SingletonBehaviour<T>` / MonoBehaviour(UI)
- **멤버**: 이름, 매개변수(이름과 타입), 반환 타입, 접근 제한자. 프로퍼티는 `{ get; }`인지 `{ get; private set; }`인지까지
- **실패하는 경우**: 멤버마다 어떤 입력·상태에서 무엇을 돌려주는지(`false`, `null`, 기본값) 또는 어떤 예외를 던지는지(`ArgumentNullException`, `ArgumentOutOfRangeException`, `ArgumentException`, `InvalidOperationException`)와 그 조건
- **이번 이슈에서의 상태**: 새로 만듦 / 이번에 바뀜 / 앞 이슈에서 만든 그대로(참고만)

### 따를 규칙

- 이름은 PRD와 ADR에 정해진 것을 그대로 쓴다. ADR에 없는 이름을 새로 붙여야 하면 그 이름이 새로 정한 것임을 표시한다.
- 기존 패턴을 따른다.
  - 엔티티는 `Upgrade`처럼 생성자에서 기획 값과 상태를 검사해 예외를 던지고, 상태는 `Try…()`가 `bool`을 돌려주며 바꾼다.
  - 바깥에는 `IReadOnlyUpgrade`처럼 바꾸는 메서드를 뺀 읽기 전용 인터페이스로 넘긴다.
  - 기획 값은 `UpgradeSpec`처럼 `[Serializable]` 클래스에 `[SerializeField] private _camelCase` 필드와 읽기 전용 프로퍼티를 두고, 테이블은 `UpgradeSpecTableSO`처럼 `[CreateAssetMenu]` + `IReadOnlyList<…>`로 연다.
  - 매니저는 `SingletonBehaviour<T>`를 상속하고 초기화는 `OnAwake`, 변경은 `event Action…`으로 알린다.
- CLAUDE.md 코드 규칙: PascalCase 멤버, `_camelCase` private 필드, `I` 접두 인터페이스, 접근 제한자 항상, `public` 필드 금지.
- CLAUDE.md 「작업 방식」: 이슈에 필요한 만큼만 정한다. 요청에 없는 헬퍼, 기반 클래스, `TryXxx(out …)` 패턴을 만들지 않는다.

## 단계 2. 시그니처 승인 받기 (멈춤)

아래를 보여 주고 **멈춘다.**

- 파일별 시그니처(단계 3의 형식 그대로)
- ADR에 없어 새로 붙인 이름, 판단이 갈린 곳과 추천 이유
- 이 이슈에서 다루지 않는 것(뒤 이슈로 미룬 멤버나 동작)

사람이 고치라고 하면 고쳐 다시 보이고 승인을 받는다.

## 단계 3. 시그니처 적기

승인된 시그니처를 `Docs/features/{기능}/issue-{N}.md` **위쪽**에 적는다. 파일이 이미 있으면 덮어쓰기 전에 읽고, 무엇이 바뀌는지 알린다.

~~~markdown
# 이슈 {N}. <issues.md의 제목>

- 기준: [`issues.md`](issues.md) 이슈 {N}, [`prd.md`](prd.md) <관련 ADR>
- 상태: 시그니처 승인 / 시나리오 승인 대기

## 시그니처

### `<타입 이름>` (<새로 만듦 | 이번에 바뀜 | 기존>)

- 파일: `Assets/01.Scripts/.../<이름>.cs`
- 종류: <엔티티 | 읽기 전용 인터페이스 | 값 객체 | 기획 값 | ScriptableObject | 매니저 | 유스케이스 | UI>
- 따르는 패턴: `<Upgrade 등>`

```csharp
public class Attendance : IReadOnlyAttendance
{
    public const int DaysPerCycle = 7;
    public Attendance(int claimedCount, DateTime? lastClaimDate);
    public int ClaimedCount { get; private set; }
    public bool TryClaim(DateTime today);
}
```

| 멤버 | 실패하는 경우 |
| --- | --- |
| 생성자 | `claimedCount`가 0~7 밖이면 `ArgumentOutOfRangeException` |
| `TryClaim(today)` | 오늘 받을 수 없으면 `false`를 돌려주고 상태를 바꾸지 않는다 |
~~~

- 위 코드 블록 안은 예시다. 실제 이슈의 시그니처로 채운다.
- 본문이 없는 선언만 적는다. 실패하지 않는 멤버는 표에 "없음"으로 적는다.

## 단계 4. 테스트 시나리오 뽑기

시그니처의 멤버마다 시나리오를 뽑는다.

- 대상은 **EditMode로 테스트할 수 있는 멤버만**이다: `4.Domain`의 엔티티, 값 객체, 기획 값, 그리고 `Core`의 순수 코드. 매니저(`SingletonBehaviour`), 유스케이스(싱글톤을 직접 부름), 저장소(PlayerPrefs), UI는 시나리오로 만들지 않는다.
- 세 가지로 나눈다.
  - **정상**: 규칙대로 쓰는 흔한 경우
  - **경계**: 범위의 처음과 끝, 그 바로 밖(0, 1, 최댓값, 최댓값 + 1), 같은 날·다음 날·과거 날짜, 빈 값과 `null`
  - **예외**: 단계 1의 「실패하는 경우」 하나마다 최소 하나. 예외를 던지는 것과 `false`·기본값을 돌려주는 것 모두
- 형식은 한 줄에 하나다.

  ```
  - [ ] [정상] 대상 — 조건이면 기대 동작이다
  ```

  - `대상`은 `타입.멤버`로 쓴다. 예: `Attendance.TryClaim`, `Attendance 생성자`
  - 조건과 기대 동작에는 구체적인 값을 쓴다. 날짜는 `2026-12-08`, 수치는 `100`처럼.
  - 예:
    - `- [ ] [정상] Attendance.CanClaim — 받은 적 없는 기록(0칸, 날짜 없음)에서 2026-12-08에 물으면 true다`
    - `- [ ] [경계] Attendance.TryClaim — 2026-12-08에 받은 기록으로 같은 날 2026-12-08에 수령하면 false이고 기록은 바뀌지 않는다`
    - `- [ ] [예외] Attendance 생성자 — 받은 칸 수가 8이면 ArgumentOutOfRangeException을 던진다`
- 시나리오 하나는 확인하는 것이 하나다. "그리고"로 기대 동작을 여럿 묶어야 하면, 한 행동의 결과일 때만 묶는다.
- 테스트 코드, 테스트 메서드 이름, `Assert` 문을 쓰지 않는다.

## 단계 5. 시나리오 적기

`issue-{N}.md`의 시그니처 **아래**에 적는다.

```markdown
## 테스트 시나리오 (EditMode)

- 테스트 파일: `Assets/01.Scripts/Tests/Editor/<도메인>/<이름>Tests.cs`

### `<타입 이름>`

- [ ] [정상] ...
- [ ] [경계] ...
- [ ] [예외] ...
```

테스트 파일 경로는 `issues.md`의 완료 조건에 적힌 경로를 쓴다. 없으면 기존 `Tests/Editor/<도메인>/` 규칙을 따른다.

## 단계 6. 완료 조건과 대조하기

이슈의 완료 조건과 시나리오를 하나씩 맞댄다.

- **EditMode 완료 조건**: 조건마다 그것을 확인하는 시나리오가 있는지 본다. 없으면 시나리오를 더한다. 대조표를 `issue-{N}.md`에 적는다.

  ```markdown
  ## 완료 조건 대조

  | EditMode 완료 조건 (issues.md) | 시나리오 |
  | --- | --- |
  | Given … When … Then … | [정상] Attendance.CanClaim — … |
  ```

  - 완료 조건이 이 이슈의 시그니처로는 확인할 수 없으면(멤버가 없음, 이름이 다름) 시나리오를 지어내지 말고 대조표에 "확인 못 함"과 이유를 적어 단계 7에서 알린다.
  - 반대로 완료 조건에 없는 시나리오(경계·예외에서 더한 것)는 그대로 둔다. 대조표에 넣지 않아도 된다.
- **Play로 확인 완료 조건**: 시나리오로 만들지 않는다. `issue-{N}.md` 끝에 따로 옮겨 적는다. Given-When-Then 문장을 바꾸지 않고 그대로 옮긴다.

  ```markdown
  ## Play로 확인 (시나리오로 만들지 않음)

  - [ ] Given … When … Then …
  ```

- 이슈에 EditMode 완료 조건이 "없음"이면 테스트 시나리오 절에 "없음"과 `issues.md`가 적은 이유를 적고, Play로 확인만 옮긴다.

## 단계 7. 시나리오 승인 받기 (멈춤)

아래를 보여 주고 **멈춘다.** 승인 전에는 테스트 코드 작성 등 다음 단계로 넘어가지 않는다.

- 시나리오 수(정상 / 경계 / 예외별)와 목록
- 대조에서 더한 시나리오, "확인 못 함"인 완료 조건
- Play로 옮긴 완료 조건 수

승인되면 `issue-{N}.md`의 상태를 「시나리오 승인」으로 바꾸고, 다음 단계는 이 시나리오를 실패하는 EditMode 테스트로 바꾸는 일이라고 알린다.
