# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## 게임

세로 화면(1080×2400) 2D 클리커다. 카피바라를 눌러 골드를 벌고, 골드로 업그레이드를 산다.

- Unity 6000.3.22f1, URP 2D Renderer (`Assets/14.Rendering/UniversalRP.asset`, `Renderer2D.asset`)
- 씬은 `Assets/00.Scenes/GameScene.unity` 하나이며 빌드 씬 목록에도 이것만 있다.
- HUD의 Canvas Scaler는 Scale With Screen Size, 기준 해상도 1080×2400이다.

## 범위

- 만드는 것: 카피바라 클릭, 오리 자동 공격, 골드와 젬, 손맛 연출과 대미지 플로터, 업그레이드 5종, 이메일 로그인과 회원가입, 출석체크 7칸, 게임 서버 저장
- 만들지 않는 것: 피버, 동료 3종과 동료 탭, 상점·결제·광고, 룰렛·퀘스트, 랭킹·공지·펀챗, 소셜 로그인, 보너스 카피바라, 오브젝트 풀링, 통계 화면
- 요청에 없는 기능은 추가하지 않는다.

## 용어

| 기획의 말 | 코드 이름 |
| --- | --- |
| 카피바라 | `Capybara` |
| 오리의 자동 공격 | `AutoClicker` |
| 골드·젬 | `CurrencyType.Gold`, `CurrencyType.Gem` |
| 재화 | `Currency` |
| 클릭 파워·자동 파워 | `ClickPower`, `AutoPower` |
| 업그레이드 | `UpgradeType`, `UpgradeSpec` |
| 계정 | `Account`, `PlayerId` |
| 출석 | `AttendanceManager` |

## 파일 자리

`Assets/` 최상위 폴더는 번호 접두사 규칙을 따른다. 새 에셋은 맞는 번호 폴더에 두고, 인게임 에셋은 그 아래 `Ingame/`에 둔다.

| 폴더 | 용도 |
| --- | --- |
| `00.Scenes` | Scene |
| `01.Scripts` | 게임 C# 스크립트 |
| `02.Prefabs` | 재사용 프리팹 (`Ingame/`: Stage, Capybara, Duck, DamageFloater) |
| `03.Sprites` | 캐릭터·오브젝트·배경 스프라이트 |
| `04.Textures` | 머티리얼·셰이더용 텍스처 |
| `05.Animations` | Animation Clip, Animator Controller |
| `06.Materials` | Material |
| `07.Shaders` | Shader, Shader Graph |
| `08.VFX` | Particle System, Trail 등 시각 효과 |
| `09.Audio` | BGM, SFX |
| `10.UI` | UI 에셋과 프리팹 (`Prefabs/`: HUD, UI_UpgradeItem, UI_Login, UI_AttendancePopup / `Sprites/`: UI 스프라이트) |
| `11.Data` | ScriptableObject, CSV, JSON 등 기획 값 |
| `12.Fonts` | 폰트와 TextMesh Pro 에셋 |
| `13.Physics` | Physics Material |
| `14.Rendering` | Render Pipeline, Renderer 설정 |
| `15.Settings` | Input Actions, 씬 템플릿 등 설정 에셋 |
| `16.Editors` | 에디터 전용 스크립트와 도구 |
| `19.ThirdParty` | 외부 에셋, 플러그인, 라이브러리 |

- `Assets/05.Animations/Ingame`의 클립(`Capybara_Idle`, `Duck_Idle`)과 Animator Controller(`Capybara`, `Duck`)는 요청 없이 고치지 않는다.
- Unity가 생성한 파일과 폴더(`*.csproj`, `*.sln`, `Library`, `Temp`, `Logs`, `UserSettings`)는 손으로 고치지 않는다.
- 씬·프리팹 수정과 에셋 이동은 Unity Editor(또는 `AssetDatabase` API)로 한다. `.meta` 파일은 에셋과 함께 옮겨야 GUID 참조가 유지된다.

## GameScene 구성

- Hierarchy는 `--- Click ---`, `--- Game ---`, `--- UI ---`, `--- Manager ---` 네 묶음이다. 새 오브젝트도 맞는 묶음 아래에 둔다.
- `Main Camera`와 `Global Light 2D`는 묶음 밖에 있다.
- `--- Game ---` 아래에 Stage, Capybara, Duck 프리팹 인스턴스가 있다.
  - Capybara: 루트에 Box Collider 2D, 자식 `Visual`에 Sprite Renderer와 Animator
  - Duck: 루트에 Sprite Renderer와 Animator
- `--- UI ---` 오브젝트 자체에 EventSystem과 InputSystemUIInputModule이 붙어 있고, 그 아래에 HUD 프리팹이 있다.

## 인게임 구조

클릭(또는 오리의 자동 공격)이 `ClickInfo`가 되어 `Capybara.Hit`으로 들어가고, 골드 적립과 연출이 이어진다.

```
Clicker (--- Click ---)      ─┐ Pointer.current 누름 → Physics2D.OverlapPoint → Capybara
AutoClicker (Duck)           ─┴ 일정 간격마다 Capybara를 직접 때림
        │  ClickInfo(Damage, HitPosition, ClickType)
        ▼
Capybara.Hit(ClickInfo)
        ├─ GameManager.AddGold → OnCurrencyChanged → UI_Currency가 화면 갱신
        └─ FeedbackContainer.PlayAll → 자식의 모든 IFeedback.PlayFeedback
```

| 스크립트 | 위치 | 역할 |
| --- | --- | --- |
| `Clicker` | `InGame/Click` | 화면 누름을 월드 좌표로 바꿔 그 자리의 `Capybara`를 때린다. 대미지는 `ClickPower`, `ClickType.Manual` |
| `AutoClicker` | `InGame/Click` | `_interval`마다 `Capybara`를 때린다. 대미지는 `AutoPower`, `ClickType.Auto` |
| `Capybara` | `InGame/Capybara` | `Hit`에서 골드를 올리고 `FeedbackContainer`로 연출을 재생한다 |
| `ClickInfo` | `Core/Click` | `Damage`, `HitPosition`, `ClickType`을 담은 읽기 전용 구조체. 클릭 정보는 이것으로만 넘긴다 |
| `ClickType` | `Core/Click` | `Manual`(손 클릭), `Auto`(오리) |
| `FeedbackContainer` | `InGame/Feedback` | 자식의 `IFeedback`을 `Awake`에서 모아 `PlayAll`로 한꺼번에 재생한다 |
| `IFeedback` | `InGame/Feedback` | 연출 인터페이스. `PlayFeedback(ClickInfo)` 하나만 가진다 |
| `GameManager` | `OutGame` | 골드·젬과 `ClickPower`·`AutoPower`를 들고 `OnCurrencyChanged`를 발생시킨다 |

- 연출 종류: `ScaleFeedback`, `FlashFeedback`, `CameraShakeFeedback`, `SoundFeedback`, `DamageFloaterFeedback`, `ClickEffectFeedback`. 모두 `IFeedback`을 구현하며 `Capybara` 아래에 붙는다.
- 새 연출은 `IFeedback`을 구현해 `Capybara` 자식에 붙이면 된다. `Capybara`와 `FeedbackContainer`는 고치지 않는다. 추가 절차는 `add-feedback` 스킬을 따른다.
- `ClickEffectFeedback`은 `ClickType.Manual`일 때만 재생한다. 연출이 클릭 종류별로 달라야 하면 `ClickInfo.ClickType`으로 가른다.
- `DamageFloaterFeedback`과 `ClickEffectFeedback`은 Lean Pool(`LeanPool.Spawn`/`Despawn`)로 프리팹을 재사용한다.
- 클릭과 자동 공격은 `Capybara`만 안다. `Capybara`가 `Clicker`나 `AutoClicker`를 참조하지 않는다.

## UI

- 제공 UI 프리팹과 자식 이름을 그대로 사용한다. 코드로 UI를 새로 만들지 않는다.
- uGUI와 TextMesh Pro를 사용한다. 기본 TMP 글꼴 대신 `Assets/12.Fonts/Game`의 `LilitaOne SDF`(LILITAONE-REGULAR)와 `ONE-Mobile-POP SDF`를 쓰고, 세로 화면에서 배치를 확인한다.

## 입력

- 신형 Input System만 쓴다. 누름은 `Pointer.current`로 받고 `Input.GetMouseButtonDown`은 쓰지 않는다.
- 액션 파일은 `Assets/15.Settings/InputSystem_Actions.inputactions`다.
- uGUI의 EventSystem에는 `InputSystemUIInputModule`을 쓴다.

## 코드 규칙

Microsoft .NET 코딩 컨벤션을 따른다. `.editorconfig`가 `Assets/01.Scripts/**.cs`에 아래 규칙을 적용하고, pre-commit 훅이 위반을 막는다.

| 대상 | 규칙 | 예 |
| --- | --- | --- |
| 클래스·구조체·열거형·메서드·프로퍼티·이벤트·로컬 함수 | PascalCase | `Capybara`, `Hit`, `ClickPower` |
| private 필드 | `_camelCase` | `_clickPower` |
| 매개변수·지역 변수 | camelCase | `damage` |
| private const·private static readonly | PascalCase | `MaxLevel` |
| 인터페이스 | `I` + PascalCase | `IFeedback` |
| 들여쓰기 | 공백 4칸 | |
| 중괄호 | 새 줄에서 연다 (Allman). 한 줄짜리 제어문은 생략 가능, 여러 줄이면 필수 | |
| 접근 제한자 | 인터페이스 멤버를 빼고 항상 적는다 | |

Unity에서 더 지키는 것:

- 인스펙터로 내보낼 필드는 `[SerializeField] private _camelCase`로 쓴다. public 필드를 쓰지 않는다.
- `Awake`, `Update` 같은 Unity 메서드에도 `private`을 적는다.
- 매니저 스크립트(`GameManager`, `AttendanceManager` 등)는 `Assets/01.Scripts/Core/SingletonBehaviour.cs`의 `SingletonBehaviour<T>`를 상속해 만든다. 예: `public class GameManager : SingletonBehaviour<GameManager>`. 접근은 `GameManager.Instance`로 한다.
- 매니저는 UI를 알지 못한다. 매니저 안에 `TextMeshProUGUI` 같은 UI 참조나 UI 갱신 코드를 두지 않는다. 값이 바뀌면 `event Action`(예: `OnCurrencyChanged`)만 발생시키고, UI 스크립트(`UI_Currency` 등)가 `OnEnable`에서 구독, `OnDisable`에서 해제한 뒤 매니저의 값을 읽어 화면을 갱신한다. `GameManager`와 `UI_Currency`가 이 구조다.
- 코드에 한국어 주석을 단다. 클래스 위에 무엇을 하는 클래스인지 한 줄, 메서드 안에는 단계마다 한 줄을 적는다.

## 명령어

아래 명령은 프로젝트 루트에서 실행한다. `CapybaraClicker.sln`은 Unity가 만드므로 없으면 Unity에서 Preferences > External Tools > Regenerate project files로 생성한다.

```sh
# 로컬 dotnet 도구(Husky.Net) 복원과 git 훅 등록 (clone 후 1회)
dotnet tool restore
dotnet husky install

# 코드 스타일 검사 (pre-commit 훅과 같은 명령)
dotnet format CapybaraClicker.sln --verify-no-changes --severity warn --include Assets/01.Scripts/

# 코드 스타일 자동 수정
dotnet format CapybaraClicker.sln --severity warn --include Assets/01.Scripts/
```

pre-commit 훅은 스테이징한 파일만이 아니라 `Assets/01.Scripts` 전체를 검사한다.

## 커밋 메시지 (`.husky/commit-msg`)

Conventional Commits 형식이며 본문이 필수다 (제목, 빈 줄, 본문 1줄 이상).

```
<type>[!]: <description>

<detail>
```

- 변경이 많으면 한 번에 커밋하지 않고 의미 있는 작업 단위로 나눠 여러 커밋으로 만든다. 한 커밋에는 하나의 목적만 담고, 요청과 무관한 변경(씬·에셋의 자동 수정 등)은 섞지 않는다.
- scope(`feat(growth):`의 괄호 부분)는 쓰지 않는다. 훅은 허용하지만 이 저장소에서는 `type: description`만 쓴다.

- 기본 타입: `feat`, `fix`, `docs`, `style`, `refactor`, `perf`, `test`, `build`, `ci`, `chore`, `revert`
- 게임 개발 타입: `gameplay`, `asset`, `level`, `balance`, `ui`, `audio`, `vfx`, `anim`, `content`

```
feat: 캐릭터 성장 기능 추가

경험치 누적과 레벨업 시 능력치 증가를 구현합니다.
```

## 작업 방식

- 요청받은 범위 밖의 파일을 고치지 않는다.
- 과도하게 추상화하지 않는다. 지금 필요한 만큼만 쓰고, 요청에 없는 함수 분리·인터페이스·기반 클래스·헬퍼·`TryXxx(out …)` 패턴을 미리 만들지 않는다. "함수로 분리해 줘"처럼 범위가 정해지지 않은 요청은 함수 하나로 나누는 데서 멈추고, 더 나눌지는 묻는다.
- 코드를 고친 뒤에는 Unity Console에 컴파일 오류가 없는지 확인한다.
