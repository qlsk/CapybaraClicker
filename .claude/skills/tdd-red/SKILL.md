---
name: tdd-red
description: issue-{N}.md의 승인된 테스트 시나리오를 실패하는 NUnit EditMode 테스트로 바꾼다. 시그니처대로 NotImplementedException만 던지는 껍데기(stub)를 만들어 컴파일되게 하고, 새 테스트가 구현이 없어서 실패하는지 확인한다. 예: /tdd-red 1, 이슈 2 실패하는 테스트 만들어 줘
argument-hint: "<이슈 번호> [기능 폴더 이름]"
---

# tdd-red

`test-scenarios` Skill로 승인된 시나리오를 **실패하는 테스트**로 바꾼다. TDD의 Red 단계다. 다음 단계(Green)에서 구현을 넣어 통과시킨다.

## 입력

`$ARGUMENTS`

- 첫 값은 이슈 번호 `{N}`, 둘째 값이 있으면 기능 폴더 이름 `{기능}`이다. 예: `/tdd-red 1`, `/tdd-red 2 attendance`
- 기능 폴더 이름이 없으면 `Docs/features/*/issue-{N}.md`를 찾는다. 하나뿐이면 그 기능을 쓰고, 여럿이면 **멈추고** 묻는다.
- `issue-{N}.md`가 없으면 멈추고 `/test-scenarios {N}`을 먼저 하라고 알린다.

문서 폴더는 저장소에 `Docs/`(대문자 D)로 올라가 있다.

## 제약

- **테스트 파일과 stub만 만든다.** stub에 구현을 넣지 않는다.
- 씬, 프리팹, 에셋(`.asset`)을 만들거나 고치지 않는다.
- `issue-{N}.md`, `issues.md`, `prd.md`를 고치지 않는다.
- 기존 코드(다른 기능의 클래스, 기존 테스트)를 고치지 않는다.
- 커밋은 사람이 요청할 때만 한다(타입 `test`, scope 없음, 본문 필수).

## 단계 1. 읽기

- `Docs/features/{기능}/issue-{N}.md`
  - **상태 줄을 먼저 본다.** 「시나리오 승인」이 아니면(예: 「시나리오 승인 대기」) **멈추고** 시나리오를 승인할지 묻는다. 승인 없이 테스트를 만들지 않는다.
  - 「시그니처」: 파일 자리, 종류, 선언, 실패하는 경우
  - 「테스트 시나리오 (EditMode)」: 테스트 파일 경로와 시나리오 목록
- 앞 이슈의 `issue-*.md`: 이미 구현된 타입은 stub을 만들지 않는다
- `CLAUDE.md` 「코드 규칙」
- 기존 테스트의 모양: `Assets/01.Scripts/Tests/Editor/Upgrade/UpgradeTests.cs`, `Assets/01.Scripts/Tests/Editor/Currency/CurrencyTests.cs`
- 지금 코드에 이미 있는 파일: 시그니처의 파일 자리에 파일이 이미 있으면 덮어쓰지 않는다(아래 단계 2 참고)

## 단계 2. stub 만들기

목적은 **테스트가 컴파일되게 하는 것**이다.

### 무엇을 만드나

- **테스트가 참조하는 타입만** stub으로 만든다. 시나리오의 대상 타입과, 그 시그니처에 나오는 이 기능의 다른 타입(매개변수·반환 타입)이다.
- 매니저(`SingletonBehaviour`), 유스케이스, 저장소, UI 스크립트는 테스트가 참조하지 않으므로 만들지 않는다. 이들은 「Play로 확인」 완료 조건을 맞추는 단계에서 만든다. Green 단계(`tdd-green`)도 테스트에 없는 기능이라 만들지 않는다. Unity 메시지(`Awake`, `Start`, `OnEnable`)가 예외를 던지는 컴포넌트가 생기는 것도 막는다.
- 시그니처의 파일이 이미 있으면(앞 이슈에서 구현됨) 고치지 않는다. 시그니처가 「이번에 바뀜」인 멤버만 기존 파일에 stub 멤버로 더한다. 기존 멤버의 본문은 건드리지 않는다.

### 어떻게 만드나

- 파일 자리, 타입 이름, 상속·인터페이스, 특성(`[Serializable]`, `[CreateAssetMenu]`), 필드 선언(`[SerializeField] private …` 과 초기값), 상수, 멤버 시그니처를 `issue-{N}.md`와 **글자 그대로** 맞춘다.
- 메서드, 프로퍼티, 생성자의 본문에는 아래 한 줄만 둔다.

  ```csharp
  throw new NotImplementedException();
  ```

  - 프로퍼티: `public int Level => throw new NotImplementedException();`
  - `{ get; private set; }` 자동 프로퍼티는 자동 프로퍼티로 둔다(본문이 없으므로 구현이 아니다).
- 예외: **Unity가 직접 부르는 것**은 던지지 않고 비워 둔다. `[Serializable]` 클래스의 매개변수 없는 생성자(직렬화가 부름)가 여기에 해당한다. 본문은 `{ }`로 두고 주석을 단다.
- 인터페이스는 선언 그대로 만든다(본문이 없다).
- 주석(CLAUDE.md): 클래스 위에 무엇을 하는 클래스인지 한 줄을 단다. 시그니처에 적힌 뜻을 쓴다. 본문에는 `// 구현 전 껍데기: Green 단계에서 채운다.` 한 줄을 단다.
- `using`은 필요한 것만 둔다(`System`은 `NotImplementedException` 때문에 필요하다).

## 단계 3. 시나리오를 NUnit 테스트로 바꾸기

### 자리

- `issue-{N}.md` 「테스트 시나리오」의 **테스트 파일** 경로에 만든다. 예: `Assets/01.Scripts/Tests/Editor/Attendance/AttendanceRewardTests.cs`
- 클래스 이름은 파일 이름과 같다. 네임스페이스는 기존 테스트처럼 쓰지 않는다.
- 클래스 위에 한 줄 주석: 무엇을 확인하는 테스트인지.

### 하나에 하나

- 시나리오 한 줄이 `[Test]` 메서드 하나다. 합치거나 나누지 않는다.
- 시나리오 순서(정상 → 경계 → 예외)대로 놓는다. 대상 타입이 여럿이면 타입마다 모으고, 사이에 `// ===== <타입 이름> =====` 같은 구분 주석을 단다.

### 이름

시나리오의 「조건이면 기대 동작이다」 부분을 밑줄로 이은 한국어 메서드 이름으로 한다. 기존 테스트(`레벨이_0이면_비용은_기본_비용이다`)와 같은 모양이다.

- `[정상]`, `대상 —` 부분은 이름에 넣지 않는다.
- 띄어쓰기는 `_`로 바꾼다.
- C# 이름에 쓸 수 없는 글자는 빼거나 말로 바꾼다.
  - 백틱, 괄호, 쉼표, 마침표, 따옴표는 뺀다. 예: `` `CurrencyType.Gem` `` → `CurrencyTypeGem` 또는 `젬`
  - `-1` → `음수_1`, `double.NaN` → `NaN`, `double.PositiveInfinity` → `양의_무한대`, `2026-12-08` → `2026_12_08`
  - 숫자로 시작하지 않게 한다.
- 이름이 겹치면 조건의 다른 점을 더해 구별한다. 이름을 바꿨으면 결과 보고에 적는다.
- 예: `[정상] AttendanceReward.ToCurrency — 젬 100인 보상이면 종류가 젬이고 금액이 100인 Currency를 돌려준다` → `젬_100인_보상이면_종류가_젬이고_금액이_100인_Currency를_돌려준다`

### 본문

준비 / 실행 / 확인 주석을 단다. 기존 테스트의 문체를 따른다.

```csharp
[Test]
public void 젬_100인_보상이면_종류가_젬이고_금액이_100인_Currency를_돌려준다()
{
    // 준비: 젬 100인 출석 보상을 만든다.
    AttendanceReward reward = new AttendanceReward(CurrencyType.Gem, 100);

    // 실행: Currency 값으로 바꾼다.
    Currency currency = reward.ToCurrency();

    // 확인: 종류가 젬이고 금액이 100이어야 한다.
    Assert.That(currency, Is.EqualTo(new Currency(CurrencyType.Gem, 100)));
}
```

- 확인은 시나리오의 기대 동작 하나다. 한 행동의 결과를 여럿 확인할 때는 `Assert.That`을 여러 줄로 쓴다.
  - `Assert.Multiple`은 쓰지 않는다. Unity에 들어 있는 NUnit 버전에는 없어 `CS0117` 컴파일 오류가 난다.
- 예외 시나리오는 `Assert.Throws<예외 타입>(() => …)`로 쓴다. 예외 타입은 시나리오에 적힌 것 그대로다.
- "예외 없이"를 확인하는 시나리오는 `Assert.DoesNotThrow` 뒤에 값을 확인한다.
- 실수 비교는 기존 테스트처럼 `Within(Tolerance)`를 쓴다. 날짜는 `new DateTime(2026, 12, 8)`처럼 시나리오의 값 그대로 만든다.
- ScriptableObject는 `ScriptableObject.CreateInstance<T>()`로 만들고, 확인 뒤 `Object.DestroyImmediate`로 지운다.
- 준비에는 이 이슈의 stub이 아닌 **이미 구현된 타입**(예: `Currency`)을 마음껏 쓴다. 이 이슈의 stub은 실행 단계에서만 부르는 것이 좋지만, 생성자처럼 준비에 꼭 필요하면 써도 된다(그때 실패 위치가 준비 단계가 된다는 것을 보고에 적는다).
- 테스트끼리 상태를 나누지 않는다. `PlayerPrefs`, 싱글톤, 씬을 쓰지 않는다.

## 단계 4. 컴파일하고 EditMode 테스트 돌리기

### 명령

Unity Editor가 열려 있어야 한다. 프로젝트 루트에서 돌린다.

```sh
# 스크립트 다시 컴파일
unity recompile --json --no-banner --non-interactive

# EditMode 테스트 모두 실행. 테스트 하나가 {"fullName": ..., "status": ..., "message": ...} 한 줄로 나온다
unity command test run --mode editor --json --no-banner --non-interactive
```

- `unity` 명령이 없거나 Editor가 닫혀 있어 실행할 수 없으면 **멈추고** 알린다. 테스트 결과를 추측해 보고하지 않는다.
- 코드 스타일도 확인한다: `dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/`. 어긋나면 `--verify-no-changes`를 뺀 명령으로 고친 뒤 다시 확인한다.

### 결과 판단

| 결과 | 할 일 |
| --- | --- |
| 컴파일 오류 | 테스트나 stub의 오타·`using`·시그니처 불일치를 고친다. 시그니처를 `issue-{N}.md`와 다르게 바꾸지 않는다. 시그니처 자체가 컴파일되지 않으면 멈추고 알린다 |
| 새 테스트가 `NotImplementedException`으로 실패 | 맞다. Red 상태다 |
| 예외 시나리오가 "`ArgumentOutOfRangeException`을 기대했지만 `NotImplementedException`이 났다"로 실패 | 맞다. 실패 이유가 구현 없음이다 |
| 새 테스트가 다른 이유로 실패 (`NullReferenceException`, 잘못된 기대값, 준비 코드의 실수 등) | 테스트를 고친다. 시나리오의 뜻은 바꾸지 않는다 |
| 새 테스트가 처음부터 통과 | 고치지 말고 왜 통과하는지 알린다. 예: 이미 구현된 타입(`Currency`)이 동작을 맡음, stub이 아닌 필드 초기값·자동 프로퍼티만 확인함, 확인이 비어 있음 |
| 기존 테스트가 실패 | 기존 테스트를 고치지 않는다. 이번 stub이 이름을 겹치게 했는지 등 원인을 찾고, 이번에 만든 파일에서만 고친다. 고칠 수 없으면 멈추고 알린다 |

새 테스트가 모두 구현 없음으로 실패하고 기존 테스트가 모두 통과할 때까지 고치고 다시 돌린다.

### Stop 훅과 Red 상태

`.claude/hooks/domain-tests.sh`(Stop 훅)는 커밋하지 않은 `4.Domain` 변경이 있으면 EditMode 테스트를 돌리고, 실패가 있으면 응답을 끝내지 못하게 막는다. Red 단계는 **일부러 테스트가 실패한 채로 끝나므로** 이 훅이 실패를 알린다.

- 훅이 알린 실패가 **이번에 만든 새 테스트뿐이고 이유가 모두 `NotImplementedException`이면** 의도한 Red 상태다. 테스트나 stub을 고치지 말고, 구현을 넣지 말고, 그대로 결과를 보고하고 끝낸다.
- 훅이 알린 실패에 기존 테스트가 있거나 다른 이유가 있으면 위 표대로 다룬다.
- CLAUDE.md의 "`4.Domain`을 고친 뒤에는 EditMode 테스트가 모두 통과해야 끝난 것이다"는 Green 단계의 완료 조건이다. Red 단계의 보고에 이 점을 한 줄 적는다.

## 단계 5. 결과 보고

첫 줄을 이 형식으로 쓴다.

> 새 테스트 **{새 개수}**개 중 **{실패 개수}**개 실패, 기존 테스트 **{기존 개수}**개 통과

그 아래에:

- 만든 파일: stub 파일과 테스트 파일 경로
- 새 테스트 목록: 메서드 이름, 시나리오 분류([정상]/[경계]/[예외]), 실패 메시지 요약(`NotImplementedException` 등)
- 처음부터 통과한 테스트가 있으면 그 이름과 이유
- 이름을 바꾼 테스트(겹침, 쓸 수 없는 글자)
- 기존 테스트가 하나라도 실패했으면 그 이름과 이유 (이때 첫 줄의 "통과" 숫자에 넣지 않고 "기존 테스트 {n}개 중 {m}개 통과"로 쓴다)
- Stop 훅이 Red 실패를 알리는 것은 의도한 것이라는 한 줄
- 다음 단계: 구현을 넣어 새 테스트를 통과시키는 Green 단계
