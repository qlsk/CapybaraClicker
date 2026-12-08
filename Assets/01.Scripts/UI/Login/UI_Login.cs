using System.Collections;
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

    // GameScene을 불러오는 중인지 여부. 두 번 불러오지 않게 막는다.
    private bool _isLoading;

    // 가입과 로그인을 한 번에 처리하는 유스케이스.
    private readonly LogInOrRegisterUseCase _logInOrRegisterUseCase = new LogInOrRegisterUseCase();

    private void Start()
    {
        // 처음에는 안내 글을 비워 둔다.
        _messageText.text = string.Empty;

        // 로그인 버튼 누름을 구독한다.
        _loginButton.onClick.AddListener(OnLoginButtonClicked);
    }

    private void OnDestroy()
    {
        if (_loginButton == null)
        {
            return;
        }

        // 로그인 버튼 누름 구독을 해제한다.
        _loginButton.onClick.RemoveListener(OnLoginButtonClicked);
    }

    private void OnLoginButtonClicked()
    {
        // 이미 GameScene을 불러오는 중이면 아무것도 하지 않는다.
        if (_isLoading)
        {
            return;
        }

        // 두 칸의 글자를 유스케이스에 넘겨 가입이나 로그인을 한다.
        AuthResult result = _logInOrRegisterUseCase.Execute(_emailInput.text, _passwordInput.text);

        // 실패하면 이유를 안내 글에 보여 준다.
        if (!result.IsSuccess)
        {
            _messageText.text = GetFailMessage(result.FailReason);
            return;
        }

        // 성공하면 로그인한 이메일을 안내 글과 Console에 남긴다.
        string message = $"로그인 성공! {AccountManager.Instance.Email}";
        _messageText.text = message;
        Debug.Log(message);

        // 로딩 화면을 보이며 GameScene을 불러온다.
        StartCoroutine(LoadGameSceneRoutine());
    }

    private IEnumerator LoadGameSceneRoutine()
    {
        // 불러오는 중으로 표시해 다시 누름을 막는다.
        _isLoading = true;
        _loginButton.interactable = false;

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
