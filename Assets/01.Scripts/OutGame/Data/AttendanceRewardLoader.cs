using System;
using System.Collections;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using UnityEngine;
using CsvHelper;
using UnityEngine.Networking;

// 서버에서 출석 보상 표(CSV)를 받아 읽고, 다 읽으면 알리는 클래스.
public class AttendanceRewardLoader : MonoBehaviour
{
    [SerializeField] private string _url = "http://10.20.0.26:8000/tables/attendance_reward";
    public List<AttendanceReward> RewardTable { get; private set; }

    // 보상 표를 다 읽었다는 알림. 받지 못하면 발생하지 않는다.
    public event Action OnLoaded;

    private void Start()
    {
        StartCoroutine(GetAttendanceRewardTable());
    }

    private IEnumerator GetAttendanceRewardTable()
    {
        UnityWebRequest request = UnityWebRequest.Get(_url);

        yield return request.SendWebRequest();

        if (request.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError($"텍스트를 받지 못했습니다. {request.result} : {request.error}");
            yield break;
        }

        Debug.Log(request.downloadHandler.text);
        using var reader = new StringReader(request.downloadHandler.text);
        using var csv = new CsvReader(reader, CultureInfo.InvariantCulture);
        // CSV 줄을 day 순서로 정렬한 뒤 출석 보상으로 바꾼다.
        RewardTable = csv.GetRecords<AttendanceRewardRow>()
            .OrderBy(row => row.Day)
            .Select(row => new AttendanceReward(row.Type, row.Amount))
            .ToList();
        Debug.Log(RewardTable);

        // 다 읽었음을 알린다.
        OnLoaded?.Invoke();
    }
}
