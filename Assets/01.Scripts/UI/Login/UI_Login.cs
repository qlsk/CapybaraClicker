using System;
using System.Collections;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// 로그인 화면에서 이메일과 비밀번호를 입력받고 로그인 버튼 입력을 받는 화면 스크립트
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;
    [SerializeField] private GameObject _loginPanel;
    [SerializeField] private GameObject _loadingPanel;
    [SerializeField] private Slider _progressSlider;
    [SerializeField] private TextMeshProUGUI _progressText;

    // 로그인 성공 뒤 불러올 씬 이름.
    private const string GameSceneName = "GameScene";

    // 비동기 씬 불러오기는 진행률 0.9에서 활성화를 기다리므로 이 값을 100%로 본다.
    private const float LoadCompleteProgress = 0.9f;

    // 진행 데이터를 끝내 불러오지 못했을 때 종료 안내를 보여 주는 시간(초).
    private const float QuitNoticeSeconds = 3f;

    // 로그인부터 GameScene 불러오기까지 진행 중인지 여부. 그동안 다른 입력을 막는다.
    private bool _isLoading;

    // 가입과 로그인을 한 번에 처리하는 유스케이스.
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    // 입력하는 동안 틀린 곳을 알려 줄 이메일·비밀번호 명세.
    private readonly ISpecification<string> _emailSpecification = new EmailSpecification();
    private readonly ISpecification<string> _passwordSpecification = new PasswordSpecification();

    private void Start()
    {
        // 처음 상태(빈 칸)로 안내 글과 로그인 버튼을 맞춘다.
        RefreshInputState();

        // 로그인 버튼 누름을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);

        // 두 칸의 글자가 바뀔 때마다 안내 글과 버튼을 다시 맞추도록 구독한다.
        _emailInput.onValueChanged.AddListener(OnInputChanged);
        _passwordInput.onValueChanged.AddListener(OnInputChanged);
    }

    private void OnDestroy()
    {
        // 로그인 버튼 누름 구독을 해제한다.
        if (_loginButton != null)
        {
            _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
        }

        // 두 칸의 글자 변경 구독을 해제한다.
        if (_emailInput != null)
        {
            _emailInput.onValueChanged.RemoveListener(OnInputChanged);
        }

        if (_passwordInput != null)
        {
            _passwordInput.onValueChanged.RemoveListener(OnInputChanged);
        }
    }

    private void OnInputChanged(string value)
    {
        // 글자가 바뀌면 안내 글과 버튼을 다시 맞춘다.
        RefreshInputState();
    }

    private void RefreshInputState()
    {
        string email = _emailInput.text;
        string password = _passwordInput.text;

        // 글자를 친 칸만 명세에 물어, 틀린 칸의 안내문을 보여 준다(이메일을 먼저 알린다).
        if (!string.IsNullOrEmpty(email) && !_emailSpecification.IsSatisfiedBy(email))
        {
            _messageText.text = _emailSpecification.ErrorMessage;
        }
        else if (!string.IsNullOrEmpty(password) && !_passwordSpecification.IsSatisfiedBy(password))
        {
            _messageText.text = _passwordSpecification.ErrorMessage;
        }
        else
        {
            _messageText.text = string.Empty;
        }

        // 불러오는 중이 아니고 유스케이스가 할 수 있다고 할 때만 버튼을 누를 수 있게 한다.
        _loginButton.interactable = !_isLoading && _logInOrRegisterUseCase.CanExecute(email, password);
    }

    private async void OnLoginButtonClicked()
    {
        // 불러오는 중이거나 입력이 규칙에 맞지 않으면 아무것도 하지 않는다.
        if (_isLoading || !_logInOrRegisterUseCase.CanExecute(_emailInput.text, _passwordInput.text))
        {
            return;
        }

        // 진행 중으로 표시하고 두 칸과 로그인 버튼을 막아, 로그인과 데이터 불러오기 동안 다른 입력을 받지 않는다.
        _isLoading = true;
        _emailInput.interactable = false;
        _passwordInput.interactable = false;
        _loginButton.interactable = false;

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 한다.
        AuthResult result = await _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        if (this == null) return;

        // 실패하면 입력을 다시 풀고 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            _isLoading = false;
            _emailInput.interactable = true;
            _passwordInput.interactable = true;
            _loginButton.interactable = true;
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 진행 데이터를 불러온다. 실패하면 매니저가 정해진 횟수만큼 다시 시도한다.
        try
        {
            await PlayerDataManager.Instance.LoadAsync();
        }
        catch (InvalidOperationException exception)
        {
            // 재시도까지 모두 실패하면 입력을 막은 채 종료를 안내하고, 잠시 뒤 게임을 끝낸다.
            Debug.LogError(exception.Message);
            if (this == null) return;
            _messageText.text = "서버에 연결할 수 없어 게임을 종료합니다.";
            await UniTask.Delay(TimeSpan.FromSeconds(QuitNoticeSeconds));
            QuitGame();
            return;
        }

        // 업그레이드 기획 값 표를 서버에서 받아 둔다. 받지 못하면 GameScene에서 SO 표를 쓴다.
        await UpgradeSpecLoader.LoadAsync();

        if (this == null) return;

        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 로그인 패널을 끄고 로딩 패널을 켠다.
        _loginPanel.SetActive(false);
        _loadingPanel.SetActive(true);

        // GameScene을 비동기로 불러오기 시작한다.
        AsyncOperation operation = SceneManager.LoadSceneAsync(GameSceneName);

        // 다 불러올 때까지 매 프레임 진행률을 슬라이더와 글자로 보인다.
        while (!operation.isDone)
        {
            float progress = Mathf.Clamp01(operation.progress / LoadCompleteProgress);
            _progressSlider.value = progress;
            _progressText.text = $"{Mathf.RoundToInt(progress * 100f)}%";
            yield return null;
        }
    }

    private void QuitGame()
    {
        // 에디터에서는 Play를 멈추고, 빌드에서는 앱을 끝낸다.
#if UNITY_EDITOR
        UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
    }

    private string GetFailMessage(AuthFailReason? failReason)
    {
        // 실패 이유를 한국어 안내 글로 바꾼다.
        switch (failReason)
        {
            case AuthFailReason.EmailAlreadyExists:
                return "이미 가입된 이메일입니다.";
            case AuthFailReason.AccountNotFound:
                return "가입되지 않은 계정입니다.";
            case AuthFailReason.WrongPassword:
                return "비밀번호가 맞지 않습니다.";
            default:
                return "로그인에 실패했습니다.";
        }
    }
}
