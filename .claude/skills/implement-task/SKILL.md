---
name: implement-task
description: tasks.md의 태스크 하나를 번호로 받아 구현 → 컴파일·스타일 검사 → EditMode 테스트 → task-reviewer 리뷰 → 사람의 Play 확인 → 커밋 순서로 만든다. 예: /implement-task 2, /implement-task fever 3
argument-hint: "[기능 이름] <태스크 번호>"
---

# implement-task

`Docs/features/{기능}/tasks.md`의 태스크 하나를 정해진 차례로 만든다. 피버 태스크 1을 만든 순서에 리뷰를 더한 것이다.

## 입력

`$ARGUMENTS`

- `/implement-task <번호>` 또는 `/implement-task <기능 이름> <번호>`다. 예: `/implement-task 2`, `/implement-task fever 2`
- 기능 이름이 없으면 `Docs/features/*/tasks.md`를 찾는다. 하나뿐이면 그 기능으로 하고, 여럿이면 **멈추고** 어느 기능인지 묻는다. 없으면 멈추고 알린다.
- `tasks.md`에 `## 태스크 {N}.`이 없으면 멈추고, 있는 태스크 번호와 제목을 보인다.
- 문서 폴더는 저장소에 `Docs/`(대문자 D)로 올라가 있다. 문서가 `docs/features/...`라고 적어도 `Docs/features/...`를 쓴다.

## 지킬 것

- **커밋하지 않은 변경이 있으면 시작하지 않는다.** `git status --porcelain`을 보고, 변경이 있으면 파일 목록을 보이고 멈춘다.
  - 글꼴 에셋 `Assets/12.Fonts/` 아래의 변경은 씬을 저장할 때마다 생기므로 빼고 본다.
- **프리팹 파일(`*.prefab`)은 고치지 않는다.** 태스크가 프리팹 수정을 요구하면 고치지 말고 멈추고 묻는다.
- **테스트가 실패하면 테스트를 고치지 않는다.** 어느 테스트가 왜 실패했는지(테스트 이름, 메시지, 관련 코드 줄) 알린다. 구현을 고쳐 해결할 수 있으면 구현을 고친다. 테스트나 문서가 틀렸다고 보이면 멈추고 묻는다.
- **tasks.md와 ADR에 없는 것을 정해야 하면 정하지 말고 묻는다.** 예: 문서에 없는 이름, 값, 파일 자리, 호출 순서, 실패 시 동작. 추측해 채우지 않는다.
- 태스크의 「이번에 만들지 않는 것」과 다음 태스크의 일을 미리 만들지 않는다.
- CLAUDE.md와 `.claude/rules/`를 따른다. 인게임 코드는 `ingame.md`, 아웃게임 코드와 UI는 `outgame.md`를 먼저 읽는다.
- 씬과 에셋은 손으로 YAML을 고치지 않고 `unity` 명령(실행 중인 Editor)으로 고친다.
- 커밋은 7단계에서 사람이 "모두 맞다"고 한 뒤에만 한다. 푸시하지 않는다.

## 명령

Unity Editor가 열려 있어야 한다. 프로젝트 루트에서 돌린다. `unity` 명령이 없거나 Editor가 닫혀 있으면 **멈추고** 알린다. 결과를 추측하지 않는다.

```sh
# 스크립트 다시 컴파일. "errors"가 0이어야 한다
unity recompile --json --no-banner --non-interactive

# EditMode 테스트 모두 실행. 테스트 하나가 {"fullName": ..., "status": ..., "message": ...} 한 줄로 나온다
unity command test run --mode editor --json --no-banner --non-interactive

# 코드 스타일 검사 (pre-commit 훅과 같은 명령). 종료 코드 0이어야 한다
dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/

# 스타일 자동 수정 (검사가 실패했을 때)
dotnet format CapybaraClicker.sln --severity warn --include Assets/01.Scripts/

# Editor 명령 찾기 (씬·에셋 연결)
unity command --query "<찾을 말>" --detail compact --no-banner
```

- 씬과 에셋 연결에 쓰는 Editor 명령의 예: `component set_field`(인스펙터 참조·값 연결), `scene save`, 한 번에 많이 만들 때는 `script run`(프로젝트 밖 `.cs` 파일의 정적 메서드를 실행해 `AssetDatabase`로 에셋을 만듦). `script run`에 쓰는 임시 `.cs`는 `Assets/` 밖에 두어 저장소에 남기지 않는다.
- 테스트 결과는 `^{"fullName"`으로 시작하는 줄만 골라 `status`(`Passed`/`Failed`)와 `message`를 본다. 매번 **모든** EditMode 테스트를 돌린다.

## 차례

### 1. 읽기

1. `Docs/features/{기능}/tasks.md`
   - `## 태스크 {N}.`의 「설명」과 「완료 조건」(「EditMode 테스트로 확인」, 「Play로 확인」)
   - 「이번에 만들지 않는 것」. 절이 없으면 설명 안의 "넣지 않는다", "태스크 M에서 넣는다" 문장
   - 「공통 준비」. 절이 없으면 「모든 태스크에 공통인 완료 조건」
   - 다음 태스크들의 설명(앞당겨 만들지 않을 일)
2. ADR: 같은 폴더의 `adr.md`. 없으면 `prd.md`의 「3. 기술 결정」을 ADR로 읽는다. 구조(계층, 폴더, 파일), 이름(클래스, 멤버, 이벤트), 호출 순서는 ADR을 따른다.
3. 앞 태스크에서 만든 코드: tasks.md 「태스크 목록」의 「쓰는 앞 태스크」와 ADR의 파일 구성 표에 있는 파일을 먼저 읽는다. 이번 태스크가 고칠 기존 파일도 읽는다.
4. `CLAUDE.md`, 고칠 경로에 맞는 `.claude/rules/*.md`, 필요하면 `spec-fixed.md`(완료 조건의 뜻을 판단할 때).
5. 읽은 뒤, 문서에 없어 정해야 하는 것이 있으면 여기서 **멈추고** 묻는다.

### 2. 구현

1. 태스크 「설명」대로 코드를 쓴다. 계층별 파일, 이름, 동작을 설명과 ADR에 맞춘다. 한국어 주석(클래스 위 한 줄, 메서드 안 단계마다 한 줄)을 단다.
2. 씬·에셋 연결이 필요하면 1단계의 컴파일을 먼저 하고(새 스크립트가 Editor에 보여야 붙일 수 있다), `unity` 명령으로 만든다.
   - 에셋(ScriptableObject 등)을 만들고 값을 넣는다.
   - 씬에 오브젝트를 두고 컴포넌트를 붙이고 `[SerializeField]` 참조를 연결한다. 오브젝트는 CLAUDE.md 「GameScene 구성」의 맞는 묶음 아래에 둔다.
   - 씬을 저장한다(`scene save`).
   - 프리팹은 고치지 않는다.

### 3. 컴파일과 스타일

1. `unity recompile`로 컴파일 오류가 없는지 본다. 오류가 있으면 고치고 다시 한다.
2. `dotnet format --verify-no-changes`를 통과시킨다. 실패하면 자동 수정 명령을 돌리고 다시 검사한다.

### 4. EditMode 테스트

1. 태스크의 「EditMode 테스트로 확인」이 「없음」이면 테스트를 쓰지 않는다.
2. 그 밖에는 줄마다 테스트 메서드를 하나 쓴다.
   - 자리: `Assets/01.Scripts/Tests/Editor/<기능 폴더>/`. tasks.md에 적힌 테스트 파일 경로가 있으면 그것을 쓴다.
   - 이미 있는 테스트가 그 줄을 확인하면 새로 쓰지 않는다.
   - Given의 값으로 준비하고, When을 하고, Then의 값을 `Assert.That(실제, Is.EqualTo(기대))`처럼 비교한다. 기대값은 문서의 구체적인 수치를 쓴다. 실수는 `Within`, 예외는 `Assert.Throws<T>`로 확인한다.
   - 기존 테스트의 이름·주석 형식(한국어 메서드 이름, 준비·실행·확인 주석)을 따른다.
3. 테스트를 쓴 뒤 3단계(컴파일과 스타일)를 다시 한다.
4. EditMode 테스트를 **모두** 돌린다. 실패가 있으면 테스트를 고치지 않는다. 구현 문제면 구현을 고치고 3단계부터 다시 한다. 테스트나 문서가 틀렸다고 보이면 멈추고 알린다.

### 5. 리뷰

1. `task-reviewer` 서브에이전트에 `{기능} {N}`으로 리뷰를 맡긴다. 리뷰어는 이 대화를 모르므로, 기능 이름과 태스크 번호만 주고 무엇을 만들었는지 설명으로 유도하지 않는다.
2. 「꼭 고칠 것」은 고치고 **3단계부터 다시** 한다(컴파일·스타일 → 테스트 → 리뷰).
   - 고치려면 tasks.md·ADR에 없는 것을 정해야 하거나, 프리팹을 고쳐야 하거나, 테스트를 고쳐야 하는 지적이면 고치지 말고 6단계에서 이유와 함께 알린다.
3. 「고려할 것」은 문서에 근거가 분명하고 이번 태스크 범위 안이면 고친다. 아니면 고치지 않고 6단계에서 이유와 함께 알린다.
4. 같은 지적이 세 번 돌아도 해결되지 않으면 멈추고 알린다.

### 6. Play 확인 목록 보이고 멈춤

아래를 보이고 **멈춘다.** 사람의 답을 기다린다.

- 만든 것과 고친 것: 파일 목록, 씬·에셋 연결
- 컴파일, `dotnet format`, EditMode 테스트 결과(통과 n개, 실패 n개)
- 리뷰 결과: 고친 지적, **고치지 않은 지적과 그 이유**
- 「Play로 확인」 목록: 조건마다 Given·When·Then을 그대로 옮기고, 사람이 무엇을 누르고 무엇을 보면 되는지 적는다. 게임은 LoginScene에서 시작해야 GameScene의 매니저가 로그인 상태로 뜬다는 것도 적는다.

### 7. Play 결과 반영과 커밋

1. 사람이 틀린 곳을 알려 주면 고치고 **3단계부터 다시** 한 뒤 6단계에서 다시 멈춘다. EditMode로 확인할 수 있는 틀린 곳이면, 문서의 「EditMode 테스트로 확인」에 있는 줄인지 먼저 본다. 문서에 없는 테스트를 더해야 하면 묻는다.
2. 사람이 모두 맞았다고 하면 커밋한다.
   - 이번 태스크에서 만들거나 고친 파일만 스테이징한다. 글꼴 에셋(`Assets/12.Fonts/`)의 변경은 빼고 커밋한다.
   - 메시지는 `feat: <태스크를 줄인 말> (태스크 N)`이고 본문이 있어야 한다(CLAUDE.md 「커밋 메시지」). scope를 쓰지 않는다.

     ```
     feat: 피버 시작과 대미지 두 배 (태스크 2)

     <무엇을 만들었는지 한두 문장>
     ```

   - pre-commit 훅이 실패하면 고치고 새로 커밋한다. 훅을 건너뛰지 않는다.
3. 커밋 해시와 제목, 커밋에서 뺀 파일(글꼴 에셋 등)을 알린다. 푸시하지 않는다.
