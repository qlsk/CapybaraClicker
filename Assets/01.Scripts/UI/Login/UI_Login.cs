using TMPro;
using UnityEngine;
using UnityEngine.UI;

// 로그인 화면에서 이메일과 비밀번호를 입력받고 로그인 버튼 입력을 받는 화면 스크립트
public class UI_Login : MonoBehaviour
{
    [SerializeField] private TMP_InputField _emailInput;
    [SerializeField] private TMP_InputField _passwordInput;
    [SerializeField] private TextMeshProUGUI _messageText;
    [SerializeField] private Button _loginButton;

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
