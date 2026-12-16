using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.Networking;

// 서버에서 출석 보상 표(JSON)를 받아 읽고, 받지 못하면 SO 표를 쓴 뒤 다 읽었다고 알리는 클래스.
public class AttendanceRewardLoader : MonoBehaviour
{
    [SerializeField] private string _url = "http://127.0.0.1:8000/tables/attendance_reward";

    // 서버에서 받지 못했을 때 쓸 보상 표.
    [SerializeField] private AttendanceRewardTableSO _fallbackTable;

    public List<AttendanceReward> RewardTable { get; private set; }

    // 보상 표를 다 읽었다는 알림. 서버에서 받지 못해 SO 표를 썼을 때도 발생한다.
    public event Action OnLoaded;

    private void Start()
    {
        StartCoroutine(GetAttendanceRewardTable());
    }

    private IEnumerator GetAttendanceRewardTable()
    {
        // 서버에 보상 표를 요청하고 응답을 기다린다.
        using UnityWebRequest request = UnityWebRequest.Get(_url);
        yield return request.SendWebRequest();

        // 받았으면 JSON을 DTO로 읽어 출석 보상 목록으로 바꾼다. 형식이 틀리거나 재화 종류를 읽지 못하면 받지 못한 것으로 본다.
        string failReason = null;
        if (request.result == UnityWebRequest.Result.Success)
        {
            try
            {
                AttendanceRewardTableDTO table = JsonUtility.FromJson<AttendanceRewardTableDTO>(request.downloadHandler.text);
                if (table == null) failReason = "응답 본문이 비어 있습니다.";
                else RewardTable = table.ToRewards();
            }
            catch (Exception exception) when (exception is ArgumentException || exception is FormatException)
            {
                failReason = exception.Message;
            }
        }
        else
        {
            failReason = $"{request.result} : {request.error}";
        }

        // 받지 못했으면 SO 표의 값을 쓴다. SO 표도 없으면 빈 표로 두어 매니저의 검사에서 수령이 막힌다.
        if (failReason != null)
        {
            if (_fallbackTable != null)
            {
                Debug.LogWarning($"[{nameof(AttendanceRewardLoader)}] 출석 보상 표를 서버에서 받지 못해 SO 표를 씁니다. {failReason}");
                RewardTable = _fallbackTable.Rewards.ToList();
            }
            else
            {
                Debug.LogError($"[{nameof(AttendanceRewardLoader)}] 출석 보상 표를 받지 못했고 대신 쓸 SO 표도 없습니다. {failReason}");
                RewardTable = new List<AttendanceReward>();
            }
        }

        // 다 읽었음을 알린다.
        OnLoaded?.Invoke();
    }
}
