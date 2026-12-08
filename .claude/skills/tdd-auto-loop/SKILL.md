---
name: tdd-auto-loop
description: 이슈 하나(또는 2-5 같은 범위)를 받아 TDD 이슈 사이클을 사람에게 묻지 않고 끝까지 진행한다. 시나리오 → Red → Green → 화면 연결과 Play 확인 → 완료 조건 검증 → Refactor → 커밋을 단계마다 서브에이전트로 따로 돌리고, 결과는 JSON으로만 받는다. Play 확인은 Unity Editor를 직접 조작해서 하고, 자동으로 확인할 수 없는 조건만 사람이 볼 목록으로 남긴다. 예: /tdd-auto-loop 2, /tdd-auto-loop 2-5
argument-hint: "<이슈 번호 | 시작-끝> [기능 폴더 이름]"
---

# tdd-auto-loop

이슈를 받아 CLAUDE.md의 「TDD 이슈 사이클」 순서로 진행하되, **사람에게 묻지 않고 끝까지 간다.** 화면 연결과 Play 확인도 서브에이전트가 Unity Editor를 조작해서 한다. 자동으로 확인할 수 없는 Play 조건만 끝날 때 사람이 볼 목록으로 남긴다.

`/tdd-auto-loop`를 부른 것이 사이클의 모든 단계를 부른 것이다. 단계 사이에도, 하위 Skill 안에서도 사람의 승인을 기다리지 않는다.

## 입력

`$ARGUMENTS`

- 첫 값은 이슈 번호 `{N}` 또는 범위 `{시작}-{끝}`이다. 예: `/tdd-auto-loop 2`, `/tdd-auto-loop 2-5`
- 둘째 값이 있으면 기능 폴더 이름 `{기능}`이다. 없으면 `Docs/features/*/issues.md`를 찾는다. 하나뿐이면 그 기능을 쓰고, 여럿이면 STOP(0단계)이다.
- 범위면 `{시작}`부터 한 이슈씩 차례로 돌린다. 한 이슈가 STOP이면 **거기서 멈추고** 뒤 이슈는 시작하지 않는다.
- 값이 숫자나 범위가 아니면 STOP이다.

문서 폴더는 저장소에 `Docs/`(대문자 D)로 올라가 있다.

## 순서

| 단계 | 이름 | 실행 | 진행 줄의 이름 |
| --- | --- | --- | --- |
| 0 | 사전 점검 | 이 세션 | `[Check]` |
| 1 | 시나리오 | 서브에이전트(`general-purpose`)가 `/test-scenarios` | `[Scenarios]` |
| 2 | Red | 서브에이전트(`general-purpose`)가 `/tdd-red` | `[Red]` |
| 3 | Green | 서브에이전트(`general-purpose`)가 `/tdd-green` | `[Green]` |
| 4 | 화면 연결과 Play 확인 | 서브에이전트(`general-purpose`) | `[Play]` |
| 5 | 완료 조건 검증 | 서브에이전트(`ac-verifier`) | `[Verify]` |
| 6 | Refactor | 서브에이전트(`general-purpose`)가 `/tdd-refactor` | `[Refactor]` |
| 7 | 커밋 | 이 세션 | `[Commit]` |

- 각 단계는 Agent(Task) 도구로 서브에이전트를 새로 띄워 따로 실행한다. 앞 단계의 서브에이전트를 이어 쓰지 않는다.
- 진행은 단계마다 한 줄만 쓴다. 예: `[Red] OK`, `[Green] RETRY(1/3)`, `[Green] STOP(3번 실패)`, `[Red] SKIPPED(EditMode 완료 조건 없음)`, `[Play] OK(PASS 3, 사람 확인 1)`
- 범위를 돌릴 때는 이슈마다 `== 이슈 {N} ==` 한 줄로 시작한다.

## 나누어 실행하기

- **이 세션은 코드 본문을 직접 보지 않는다.** `.cs` 파일을 Read·Grep으로 열지 않고, `git diff`로 내용을 보지 않는다. 코드는 서브에이전트만 본다.
- 이 세션이 하는 일: 서브에이전트 띄우기, 결과 JSON 읽기, `git status --short`와 `git diff --name-only`로 파일 이름 보기, Unity Editor 상태 보기(`editor_status`), `issue-{N}.md` 끝에 절 쓰기, `git add`와 `git commit`
- 완료 조건 검증은 반드시 `ac-verifier` 에이전트로 한다. Green·화면 연결을 실행한 서브에이전트와 반드시 나눈다(같은 에이전트를 이어 쓰지 않는다).
- 서브에이전트는 끝날 때 결과 JSON 한 블록만 돌려준다. 이 세션은 그 JSON만 보고 다음 단계를 정한다.
- 서브에이전트에게는 앞 단계의 결과 JSON을 그대로 넘긴다. 이 세션이 코드에 대해 짐작한 내용을 덧붙이지 않는다.

## 자율 모드

**모든 서브에이전트 요청 끝에 아래 문단을 그대로 붙인다.**

```
[자율 모드]
- 하위 Skill의 사람 승인(시그니처 승인, 시나리오 승인, 고칠 목록 승인 등)은 스스로 통과한다. 승인했다고 보고 다음 단계로 간다.
- 묻지 마라. 사람에게 질문하지 않는다. 모호하면 STOP한다. 추측하지 않는다.
- 하위 Skill이 "멈추고 묻는다"고 한 자리는 모두 STOP이다. stopReason에 그 자리와 이유를 적는다.
- 커밋하지 않는다. 씬, 프리팹, 에셋(.asset)은 4단계(화면 연결과 Play 확인)에서만, Unity Editor(unity-editor-mcp 도구 또는 AssetDatabase API)로 고친다. 다른 단계에서는 만들거나 고치지 않는다.
- Play 모드에 들어갔으면 끝나기 전에 반드시 멈춘다. STOP으로 끝날 때도 멈춘다.
- 출력은 아래에 정한 JSON 한 블록만 쓴다. 그 밖의 글은 쓰지 않는다. 키 이름과 모양을 바꾸지 않고, 없는 값은 빈 배열이나 null로 둔다.
```

그 아래에 그 단계의 JSON 모양(아래 「단계별 JSON」의 예시)을 붙인다.

## 다시 하기

- **Green만** 최대 3번 한다. 실패하면 앞 시도의 JSON을 넘겨 새 서브에이전트로 다시 한다. 3번째도 실패하면 STOP이다.
- 다른 단계는 결과가 JSON이 아니거나 모양이 틀리면(키가 빠짐, 타입이 다름, JSON 밖에 글이 있음) **1번만** 다시 한다. 또 틀리면 STOP이다.
- 다시 할 때는 같은 요청에 「앞 응답이 정해진 JSON 모양이 아니었다. JSON 한 블록만 다시 내라」를 더한다. 단계 자체를 처음부터 다시 하지는 않는다(파일은 이미 바뀌어 있다).
- `status`가 `STOP`인 JSON은 모양이 맞으면 다시 하지 않는다. 그대로 STOP이다.

## STOP

STOP이면:

1. `Docs/features/{기능}/issue-{N}.md` 끝에 아래 절을 더한다. 파일이 없으면(0·1단계에서 멈춤) 만들지 않고 보고에만 적는다.

   ```markdown
   ## 자율 루프 STOP

   - 날짜: 2026-12-08
   - 단계: Green (3번째 시도)
   - 이유: AttendanceTests.같은_날_다시_수령하면_false다 — 5번 고쳐도 기대값 false가 true로 나옴
   - 마지막 결과 JSON: (그 단계의 JSON을 그대로)
   - 남은 변경: git status --short 결과 (커밋하지 않음)
   ```

2. 진행 줄을 `[{단계}] STOP({이유 짧게})`로 쓴다.
3. 커밋하지 않는다. 바뀐 파일은 그대로 둔다. 되돌리지 않는다.
4. Unity Editor가 Play 모드면(`editor_status`의 `playMode`가 `stopped`가 아님) `editor_playmode_stop`으로 멈춘다. Play 모드가 켜져 있으면 Stop 훅의 `unity recompile`이 시간 초과로 실패한다.
5. 사람에게 묻지 않고 「끝날 때」 보고를 쓰고 끝낸다. 범위를 돌리는 중이면 뒤 이슈는 시작하지 않는다.
6. Stop 훅(`.claude/hooks/domain-tests.sh`)은 커밋하지 않은 `4.Domain` 변경에서 테스트가 실패하면 응답을 끝내지 못하게 막는다. Red 뒤나 Green 중에 STOP했으면 훅이 실패를 알린다. 테스트와 코드를 고치지 말고, 훅이 알린 실패가 「자율 루프 STOP」 절에 적은 이유와 같은지만 한 줄로 확인하고 끝낸다.

## 0단계. 사전 점검

이 세션이 직접 한다. 서브에이전트를 띄우지 않는다.

- `Docs/features/{기능}/issues.md`에 이슈 `{N}`이 있고, 그 이슈에 「완료 조건」 절이 있다. 없으면 STOP.
- `git status --short`에 커밋하지 않은 변경이 없다. 있으면 STOP(목록을 보고에 적는다).
- `Docs/features/{기능}/issue-{N}.md`가 이미 있으면 STOP. 같은 이슈를 다시 하는 것인지 이어서 하는 것인지 정할 수 없기 때문이다. 사람이 정리한 뒤 다시 부르거나 `/tdd-loop`를 쓴다.
- Unity Editor가 열려 있고 Play 모드가 아니다: `editor_status`의 `playMode`가 `stopped`다. Play 모드면 STOP(사람이 쓰는 중일 수 있으므로 이 세션이 멈추지 않는다).
- 컴파일 오류가 없다: `unity recompile --json --no-banner --non-interactive`의 `"errors"`가 0이다. 명령이 없거나 Editor가 닫혀 있거나 컴파일 오류가 있으면 STOP.

모두 맞으면 `[Check] OK`.

## 1단계. 시나리오

서브에이전트 요청:

- `/test-scenarios {N} {기능}`을 실행한다.
- 시그니처 승인과 시나리오 승인은 스스로 통과하고, `issue-{N}.md`의 상태를 「시그니처 승인 / 시나리오 승인 (자율 루프)」로 둔다.
- 시나리오를 뽑을 때, 앞 이슈에서 이미 구현된 코드가 그 동작을 하고 있어 **테스트가 처음부터 통과할 것**으로 보이는 시나리오는 줄 끝에 `(이미 동작)`을 붙인다. 근거(어느 파일의 어느 멤버)를 `alreadyWorking`에 적는다.
- 이슈의 「EditMode 테스트로 확인」이 「없음」이면 시나리오를 만들지 않고 「Play로 확인」만 옮긴다.

결과 JSON:

```json
{
  "stage": "scenarios",
  "status": "OK",
  "issue": 2,
  "issueFile": "Docs/features/attendance/issue-2.md",
  "testFile": "Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs",
  "editModeConditions": 6,
  "scenarioCount": { "normal": 4, "boundary": 5, "exception": 3 },
  "alreadyWorking": [
    { "scenario": "[경계] Attendance.CanClaim — …", "reason": "Attendance.cs의 CanClaim이 이미 같은 날을 막음" }
  ],
  "uncoveredConditions": [],
  "playConditions": [
    "Given 출석 창이 열려 있고 받을 수 있을 때 When 「보상 수령」을 누르면 Then …"
  ],
  "newNames": ["GetClaimDay — 받을 수 없으면 InvalidOperationException"],
  "files": ["Docs/features/attendance/issue-2.md"],
  "stopReason": null
}
```

STOP 조건:

- 하위 Skill이 멈추고 물을 자리에 닿음(기능 폴더가 여럿, 이슈가 없음 등)
- `editModeConditions`가 1 이상인데 시나리오 합계가 **5개보다 적다**
- `uncoveredConditions`가 비어 있지 않다(EditMode 완료 조건 가운데 시나리오로 확인할 수 없는 것이 있다)
- 시그니처를 PRD·ADR에 없는 이름으로 정해야 하는데, 그 이름을 고를 근거(기존 패턴, ADR 문장)가 없다

다음:

- `editModeConditions`가 0이면 `[Red] SKIPPED(EditMode 완료 조건 없음)`, `[Green] SKIPPED(EditMode 완료 조건 없음)`을 쓰고 4단계로 간다. 그 이슈의 EditMode가 아닌 완료 조건은 모두 4단계에서 Play로 확인한다.

## 2단계. Red

서브에이전트 요청:

- `/tdd-red {N} {기능}`을 실행한다.
- 새 테스트의 실패 이유를 셋으로 나눠 센다.
  - `notImplemented`: 구현이 없어서. `NotImplementedException`으로 실패한다.
  - `existingCodeLacksBehavior`: 있는 코드가 아직 그 일을 하지 않아서. 앞 이슈에서 구현된 멤버가 예외 없이 돌지만 `Assert`의 기대값과 다르다(예: 바퀴 리셋 전이라 7이 0이 아님).
  - `other`: 그 밖. 컴파일 오류, 테스트 준비 코드에서 난 예외(`NullReferenceException` 등), 잘못된 `Assert`(시나리오와 다른 기대값, 항상 참·거짓인 확인)
- `tdd-red` Skill은 `other` 실패를 스스로 고치라고 한다. 자율 모드에서는 **테스트 오타·`using` 같은 컴파일 오류만** 고치고 다시 센다. 그래도 남은 `other`는 고치지 말고 그대로 적는다.
- `existingCodeLacksBehavior`는 `tdd-red`의 「다른 이유로 실패하면 테스트를 고친다」에 해당하지 않는다. 고치지 않는다.
- 처음부터 통과한 새 테스트는 `issue-{N}.md`에서 `(이미 동작)`이 붙은 시나리오인지 보고 `passedFromStart`(붙음)와 `passedFromStartUnmarked`(안 붙음)로 나눈다.

결과 JSON:

```json
{
  "stage": "red",
  "status": "OK",
  "testFile": "Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs",
  "newTests": 12,
  "failed": { "notImplemented": 10, "existingCodeLacksBehavior": 1, "other": 0 },
  "otherFailures": [],
  "passedFromStart": ["같은_날_다시_물으면_false다"],
  "passedFromStartUnmarked": [],
  "existingTests": { "passed": 38, "failed": [] },
  "stubFiles": [
    "Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs",
    "Assets/01.Scripts/OutGame/Attendance/4.Domain/IReadOnlyAttendance.cs"
  ],
  "files": [
    "Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs",
    "Assets/01.Scripts/Tests/Editor/Attendance/AttendanceTests.cs"
  ],
  "stopReason": null
}
```

- `otherFailures`의 항목 모양: `{ "test": "메서드 이름", "kind": "compile | setupException | badAssert", "message": "실패 메시지 앞 120자" }`

STOP 조건:

- `failed.other`가 1 이상이다
- `passedFromStartUnmarked`가 비어 있지 않다(표시하지 않았는데 처음부터 통과한다)
- `existingTests.failed`가 비어 있지 않다(기존 테스트가 깨졌다)
- 컴파일 오류가 남았다
- 시그니처 자체가 컴파일되지 않는다

## 3단계. Green (최대 3번)

서브에이전트 요청:

- `/tdd-green {N} {기능}`을 실행한다.
- 2번째·3번째 시도면 앞 시도의 Green JSON을 넘기고, `stuck`에 적힌 테스트부터 다른 방법으로 해 보라고 한다.
- 테스트 파일은 고치지 않는다. 테스트를 고쳐야만 통과한다고 판단되면 고치지 말고 `needsTestChange`에 적고 STOP한다.

결과 JSON:

```json
{
  "stage": "green",
  "status": "OK",
  "attempt": 1,
  "failedBefore": 11,
  "failedAfter": 0,
  "totalTests": { "passed": 50, "failed": 0 },
  "stuck": [],
  "needsTestChange": [],
  "testFilesChanged": false,
  "revertedFixes": [],
  "remainingStubs": [],
  "formatOk": true,
  "files": ["Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs", "Docs/features/attendance/issue-2.md"],
  "stopReason": null
}
```

- `stuck`의 항목 모양: `{ "test": "메서드 이름", "message": "실패 메시지 앞 120자", "tried": "해 본 것 한 줄" }`

이 세션의 확인:

- `git diff --name-only`와 `git status --short`로 `Assets/01.Scripts/Tests/` 아래 파일이 Red 뒤에 바뀌었는지 이름만 본다. 바뀌었으면 JSON과 상관없이 STOP(테스트를 고쳐서 통과시켰다).

다시 하기와 STOP 조건:

- `failedAfter`가 0이 아니면 `[Green] RETRY({시도}/3)`을 쓰고 다시 한다. 3번째도 0이 아니면 `[Green] STOP(3번 실패)`.
- 바로 STOP(다시 하지 않음): `needsTestChange`가 비어 있지 않다, `testFilesChanged`가 `true`다, 위의 테스트 파일 이름 확인에 걸렸다, `totalTests.failed`에 기존 테스트가 있다

## 4단계. 화면 연결과 Play 확인

이 단계 전에 이 세션이 `git status --short`로 바뀐 파일 이름 목록을 적어 둔다(아래 「이 세션의 확인」에 쓴다).

서브에이전트 요청:

- 넘길 것: `{N} {기능}`, 1단계 JSON의 `playConditions`, Green JSON(건너뛰었으면 null)
- 먼저 읽는 것: `issue-{N}.md`(시그니처, 「Play로 확인」), `issues.md`의 그 이슈, 기능 폴더의 PRD·ADR, 바꿀 코드에 맞는 규칙 파일(`Assets/01.Scripts/OutGame`·`UI`면 `.claude/rules/outgame.md`, `Assets/01.Scripts/InGame`이면 `.claude/rules/ingame.md`)
- **화면 연결**: Green이 만들지 않은 연결을 한다.
  - 코드: 매니저·유스케이스의 남은 멤버, 이벤트 발생과 구독(`OnEnable` 구독, `OnDisable` 해제), 버튼 연결, 유스케이스 호출, UI 스크립트(`UI/...`)
  - 씬·프리팹: 컴포넌트 붙이기, `[SerializeField]` 참조 연결, 버튼 이벤트 연결을 Unity Editor(unity-editor-mcp 도구 또는 AssetDatabase API)로 한다. `.unity`·`.prefab` 파일을 글로 고치지 않는다. 고친 뒤 씬과 프리팹을 저장한다.
  - 제공 UI 프리팹과 자식 이름을 그대로 쓴다. 코드로 UI를 만들지 않는다. 필요한 프리팹·자식이 없으면 만들지 말고 STOP한다.
  - `4.Domain`과 테스트 파일(`Assets/01.Scripts/Tests/`)은 고치지 않는다. Domain 규칙(계산·판정)이 틀려서 Play 조건이 안 맞으면 고치지 말고, 실패하는 테스트로 만들 시나리오를 `suggestedScenarios`에 적고 STOP한다.
  - 고친 뒤 컴파일 오류가 없고, EditMode 테스트가 모두 통과하고, `dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/`가 통과해야 한다.
- **Play 확인**: 「Play로 확인」 조건을 하나씩 Unity Editor에서 확인한다.
  - 게임은 LoginScene(빌드 0번)에서 시작한다. 조건에 맞는 씬과 상태에서 `editor_playmode_start`로 Play에 들어간다.
  - `runtime_simulate_pointer`·`runtime_simulate_key`로 누르고, `capture_game_view`로 화면을 보고, `console_get`(level `error`)으로 오류를 본다. 값은 `script_eval`이나 `component_get_properties`로 읽어도 된다.
  - 결과는 셋 중 하나다. `PASS`: 조건의 Then을 화면이나 값으로 봤다. `FAIL`: Then과 다르거나 Play 중 콘솔 오류가 났다. `CANNOT_CHECK`: 자동으로 볼 수 없다(실제 서버 계정이 필요함, 날짜를 바꿔야 함, 눈으로 판단할 연출 등). `CANNOT_CHECK`는 이유를 적는다.
  - `FAIL`이면 화면 연결 코드나 씬·프리팹 연결을 고치고 다시 확인한다. 한 조건에 고치기는 최대 2번이다. 그래도 `FAIL`이면 STOP한다.
  - Play 중에 바꾼 값은 남지 않는다. 씬·프리팹 수정은 반드시 Play 밖에서 한다.
  - 끝나면 `editor_playmode_stop`으로 Play를 멈추고 `playModeStopped`에 적는다. 스크린샷은 저장소 안에 두지 않는다.

결과 JSON:

```json
{
  "stage": "play",
  "status": "OK",
  "wired": [
    { "what": "보상 수령 버튼 → AttendanceManager.Claim 호출", "where": "Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs:42" }
  ],
  "sceneChanges": [
    { "asset": "Assets/10.UI/Prefabs/UI_AttendancePopup.prefab", "what": "UI_AttendancePopup의 _claimButton에 ClaimButton 연결" }
  ],
  "play": [
    {
      "condition": "Given 출석 창이 열려 있고 받을 수 있을 때 When 「보상 수령」을 누르면 Then …",
      "result": "PASS",
      "howChecked": "GameScene에서 출석 창을 열고 ClaimButton 위치를 눌렀다",
      "evidence": "누르기 전 골드 0, 누른 뒤 HUD 골드 100, 콘솔 오류 없음",
      "fixes": 0,
      "whatToSee": "보상 수령을 누르고 HUD 골드가 100 느는지 본다"
    }
  ],
  "consoleErrors": [],
  "tests": { "passed": 50, "failed": 0 },
  "testFilesChanged": false,
  "domainChanged": false,
  "formatOk": true,
  "playModeStopped": true,
  "suggestedScenarios": [],
  "files": [
    "Assets/01.Scripts/UI/Attendance/UI_AttendancePopup.cs",
    "Assets/10.UI/Prefabs/UI_AttendancePopup.prefab"
  ],
  "stopReason": null
}
```

- `play[].result`: `PASS` | `FAIL` | `CANNOT_CHECK`. `CANNOT_CHECK`면 `evidence`에 확인할 수 없는 이유를 적는다.
- `files`에는 이 단계에서 바꾼 코드, 씬, 프리팹을 모두 적는다(Unity가 스스로 바꾼 파일은 빼고).

이 세션의 확인:

- `editor_status`로 Play 모드가 멈췄는지 본다. 켜져 있으면 `editor_playmode_stop`으로 멈추고 STOP.
- 이 단계 전후의 `git status --short`를 비교해 `Assets/01.Scripts/Tests/`나 `4.Domain/` 아래 파일이 새로 바뀌었으면 JSON과 상관없이 STOP.

STOP 조건:

- `play`에 `FAIL`이 하나라도 있다
- `consoleErrors`가 비어 있지 않다
- `tests.failed`가 0이 아니다, `testFilesChanged`나 `domainChanged`가 `true`다, `formatOk`가 `false`다
- `playModeStopped`가 `false`다
- 필요한 프리팹·자식이 없다, `suggestedScenarios`가 비어 있지 않다(STOP 절에 그대로 옮긴다)

진행 줄: `[Play] OK(PASS {n}, 사람 확인 {CANNOT_CHECK 수})`. `play`가 모두 `CANNOT_CHECK`여도 STOP이 아니다.

## 5단계. 완료 조건 검증

서브에이전트 요청 (`ac-verifier`):

- `{N} {기능}`과 4단계 Play JSON을 넘긴다. Green·화면 연결을 실행한 서브에이전트와 다른, 새 `ac-verifier`를 띄운다.
- 「Play로 확인」 조건은 코드에 그 연결이 실제로 있는지와 Play JSON의 결과를 함께 보고 판정하라고 한다. Play JSON이 `PASS`여도 코드에 연결이 없으면 `UNMET`이다. `CANNOT_CHECK`인 조건은 코드만 보고 판정하고 `state`를 「사람 확인 필요」로 둔다.
- 에이전트 정의의 ✅/⚠️/❌ 글 형식 대신 아래 JSON으로 내라고 한다. ✅는 `MET`, ⚠️는 `PARTIAL`, ❌는 `UNMET`이다.

결과 JSON:

```json
{
  "stage": "verify",
  "status": "OK",
  "editMode": [
    {
      "condition": "Given 받은 적 없는 출석 기록일 때 When 2026-12-08에 수령하면 Then …",
      "result": "MET",
      "evidence": "AttendanceTests.받은_적_없는_기록으로_2026_12_08에_수령하면_true다, Attendance.cs:41",
      "missing": null
    }
  ],
  "boundaryGaps": [],
  "fakeImplementation": [],
  "play": [
    {
      "condition": "Given 출석 창이 열려 있고 받을 수 있을 때 When 「보상 수령」을 누르면 Then …",
      "result": "MET",
      "state": "Play 확인됨",
      "evidence": "UI_AttendancePopup.cs:42에서 Claim 호출, Play JSON PASS",
      "whatToSee": "보상 수령을 누르고 HUD 골드가 100 느는지 본다"
    }
  ],
  "suggestedScenarios": [],
  "stopReason": null
}
```

- `play[].state`: `Play 확인됨` | `사람 확인 필요`
- `boundaryGaps`, `fakeImplementation`의 항목 모양: `{ "where": "파일:줄 또는 멤버", "what": "빠진 것 한 줄" }`
- `suggestedScenarios`의 항목: `"- [ ] [경계] Attendance.CanClaim — …"` 형식의 문자열

STOP 조건:

- `editMode`나 `play`에 `PARTIAL`이나 `UNMET`이 하나라도 있다(완료 조건이 충족되지 않는다)
- `fakeImplementation`이 비어 있지 않다(기대값만 돌려주는 구현)
- `boundaryGaps`가 비어 있지 않다
- STOP이면 `suggestedScenarios`를 「자율 루프 STOP」 절에 그대로 옮긴다. 자율 루프는 시나리오를 스스로 더해 다시 돌지 않는다. 더할지는 사람이 정한다.

## 6단계. Refactor

서브에이전트 요청:

- `/tdd-refactor {N} {기능}`을 실행한다.
- 고칠 목록 승인은 스스로 통과하되, **아래 항목은 고치지 않고 `skipped`에 적는다**: 시그니처 변경, `[SerializeField]` 이름·타입 변경, 동작 변경, 이번 이슈 밖 파일
- 대상 파일은 작업 트리의 변경(`git status`)에서 찾는다. 이 루프는 아직 커밋하지 않았다.

결과 JSON:

```json
{
  "stage": "refactor",
  "status": "OK",
  "testsBefore": 50,
  "applied": [
    { "kind": "중복", "where": "Attendance.cs:30", "before": "같은 날 비교가 두 곳", "after": "private 메서드 하나로" }
  ],
  "reverted": [],
  "skipped": [
    { "item": "GetClaimDay 이름 변경", "reason": "시그니처 변경" }
  ],
  "testsAfter": { "passed": 50, "failed": 0 },
  "formatOk": true,
  "replayPlay": [],
  "files": ["Assets/01.Scripts/OutGame/Attendance/4.Domain/Attendance.cs"],
  "stopReason": null
}
```

- `reverted`의 항목 모양: `{ "item": "고치려던 것", "reason": "깨진 테스트 이름 또는 컴파일 오류" }`. 되돌린 뒤 건너뛴 것은 STOP이 아니다.
- `replayPlay`: 매니저·유스케이스·UI를 고쳐 Play로 다시 볼 조건 문장

STOP 조건:

- `testsAfter.failed`가 0이 아니다(리팩터 뒤 테스트가 깨졌다)
- `testsAfter.passed`가 `testsBefore`보다 적다
- `formatOk`가 `false`다

다음:

- `replayPlay`가 비어 있지 않으면 새 서브에이전트(`general-purpose`)로 4단계의 **Play 확인만** 그 조건에 대해 다시 한다. 화면 연결과 코드 수정은 하지 않는다(고치기 0번). 결과 JSON 모양은 4단계와 같다. `FAIL`이나 콘솔 오류가 있으면 STOP. 진행 줄: `[Play] REPLAY OK`

## 7단계. 커밋

이 세션이 직접 한다.

1. `editor_status`로 Play 모드가 아닌지 본다. 켜져 있으면 멈춘다.
2. `issue-{N}.md` 끝에 「자율 루프 결과」 절을 더한다. 「끝날 때」의 단계별 결과 표와 「사람이 볼 것」의 Play 목록을 그대로 적는다.
3. 이번 이슈의 파일만 `git add`한다.
   - 단계별 JSON의 `files`, `stubFiles`, `testFile`, `issueFile`을 모은 목록과 `git status --short`의 목록이 겹치는 파일, 그리고 그 파일들의 `.meta`(새 파일이면)
   - 씬·프리팹은 4단계 JSON의 `sceneChanges`에 적힌 것만 넣는다
   - 겹치지 않는 변경(Unity가 스스로 바꾼 폰트 에셋, `ProjectSettings/` 등)은 넣지 않고 보고에 적는다
   - `git add -A`나 `git add .`을 쓰지 않는다
4. 「feat: 출석 이슈 N …」 꼴의 메시지로 커밋한다. 출석이 아닌 기능이면 기능 이름을 바꾼다.

   ```
   feat: 출석 이슈 {N} {issues.md의 이슈 제목}

   {Domain에 들어간 동작과 화면 연결 한두 줄}. Play 확인 {PASS 수}개는 자율 루프가 Editor에서 확인했고, {CANNOT_CHECK 수}개는 사람 확인이 남았다.

   Co-Authored-By: (대화에서 정한 줄)
   ```

   - Conventional Commits, 본문 필수, scope 없음
5. pre-commit 훅(`dotnet format`)이나 commit-msg 훅이 막으면 STOP이다. 훅을 건너뛰지 않고(`--no-verify` 금지), 스스로 코드를 고치지 않는다.
6. 커밋 뒤 `git status --short`에 이번 이슈의 파일이 남아 있지 않은지 본다. 남았으면 STOP.

진행 줄: `[Commit] OK({커밋 해시})`

## 끝날 때

STOP이든 끝까지 갔든 이슈마다 아래를 남긴다. 이 보고만은 사람이 읽는 글로 쓴다.

### 단계별 결과 표

| 단계 | 결과 | 요약 |
| --- | --- | --- |
| Check | OK | |
| Scenarios | OK | 정상 4 / 경계 5 / 예외 3, 이미 동작 1 |
| Red | OK | 새 테스트 12개: 구현 없음 10, 있는 코드가 아직 안 함 1, 처음부터 통과(이미 동작) 1 |
| Green | OK (2번째 시도) | 실패 11 → 0, 전체 50개 통과 |
| Play | OK | 연결 3, 프리팹 1개 수정, PASS 2 / 사람 확인 1 |
| Verify | OK | EditMode 조건 6개, Play 조건 3개 모두 MET |
| Refactor | OK | 고침 2, 건너뜀 1 |
| Commit | OK | `a1b2c3d` feat: 출석 이슈 2 오늘 출석 보상 받기 |

- STOP한 단계 뒤는 `-`로 둔다.

### 사람이 볼 것

- **Play 확인 결과**: 「Play로 확인」 조건마다 결과(`Play 확인됨` / `사람 확인 필요`)와 `whatToSee` 한 줄. `사람 확인 필요`는 확인할 수 없던 이유도 붙인다. 자율 루프가 확인한 조건도 사람이 한 번 더 볼 수 있게 남긴다.
- **씬·프리팹 변경**: 4단계 `sceneChanges`
- **Refactor에서 건너뛴 것**
- **커밋에서 뺀 파일**
- **STOP이면**: 단계, 이유, `issue-{N}.md`의 「자율 루프 STOP」 절 위치, 커밋하지 않고 남은 변경

범위를 돌렸으면 이슈마다 위 두 절을 차례로 쓰고, 마지막에 「끝까지 간 이슈: 2, 3 / STOP: 4 / 시작 안 함: 5」 한 줄을 쓴다.
