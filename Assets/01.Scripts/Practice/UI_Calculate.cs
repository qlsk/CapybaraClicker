using System;
using System.Threading.Tasks;
using Newtonsoft.Json.Linq;
using TMPro;
using UnityEngine;
using UnityEngine.Networking;
using UnityEngine.UI;

// 입력한 두 수와 누른 버튼의 연산을 서버에 보내고, 계산 결과를 화면에 보여 주는 계산기
public class UI_Calculate : MonoBehaviour
{
    // 버튼마다 다른 연산을 부르기 위한 종류
    public enum OperationType
    {
        Add,
        Sub,
        Mul,
        Div
    }

    [Serializable]
    public class CalculateResult
    {
        public float result;
    }

    [SerializeField] private string _url = "http://127.0.0.1:8000/calculate";

    [SerializeField] private TMP_InputField _number1Input;
    [SerializeField] private TMP_InputField _number2Input;
    [SerializeField] private Button _addButton;
    [SerializeField] private Button _subButton;
    [SerializeField] private Button _mulButton;
    [SerializeField] private Button _divButton;
    [SerializeField] private TextMeshProUGUI _resultText;

    private void Start()
    {
        // 버튼마다 연산 종류를 넘겨 같은 메서드를 부른다
        _addButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Add));
        _subButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Sub));
        _mulButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Mul));
        _divButton.onClick.AddListener(() => OnOperationButtonClick(OperationType.Div));
    }

    // 버튼이 부르는 메서드라 async void로 둔다
    private async void OnOperationButtonClick(OperationType type)
    {
        int number1 = int.Parse(_number1Input.text);
        int number2 = int.Parse(_number2Input.text);

        // 1. 계산 결과를 서버에서 받아 온다. 기다렸다가 돌려받으므로 UI 코드와 나눌 수 있다
        string result = await GetCalculateAsync(number1, number2, type);

        // 받지 못했으면 실패했다고 보여 주고 끝낸다
        if (result == null)
        {
            _resultText.text = "계산하지 못했습니다";
            return;
        }

        // JSON 글자를 CalculateResult 객체로 바꾼다
        CalculateResult calculateResult = JsonUtility.FromJson<CalculateResult>(result);

        // 객체의 필드로 값을 꺼내 화면에 넣는다
        _resultText.text = calculateResult.result.ToString();
    }

    // 서버에 두 수를 보내고, 받은 계산 결과(JSON 글자)를 돌려준다. 실패하면 null을 돌려준다
    private async Task<string> GetCalculateAsync(int number1, int number2, OperationType type)
    {
        // Add → add처럼 연산 이름을 경로로, 두 수를 쿼리 매개변수로 붙인다
        string url = $"{_url}/{type.ToString().ToLower()}?number1={number1}&number2={number2}";

        // 주소로 보낼 요청을 만든다
        using UnityWebRequest request = UnityWebRequest.Get(url);

        // 요청을 보내고 응답을 기다린다. SendWebRequest()는 진행 중인 작업을 돌려준다
        await request.SendWebRequest();

        // 실패했으면 이유를 남기고 null을 돌려준다
        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"계산하지 못했습니다: {request.result}, {request.error}");
            return null;
        }

        return request.downloadHandler.text;
    }
}
