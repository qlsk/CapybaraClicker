using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;

// 서버에서 업그레이드 기획 값 표(JSON)를 받아 들고 있는 정적 클래스.
// 로그인 때 한 번 불러 두면 GameScene의 UpgradeManager가 Awake에서 바로 꺼내 쓴다.
public static class UpgradeSpecLoader
{
    private const string Path = "/tables/upgrade_spec";

    // 서버에서 받은 기획 값 표. 아직 받지 않았거나 받지 못했으면 null이고, 그때는 SO 표를 쓴다.
    public static IReadOnlyList<UpgradeSpec> Specs { get; private set; }

    // 도메인 리로드를 끈 상태로 Play 해도 이전 Play에서 받은 표가 남지 않도록 비운다.
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    private static void ResetState()
    {
        Specs = null;
    }

    // 서버에 기획 값 표를 요청한다. 받지 못하면 경고만 남기고 Specs를 null로 두어 SO 표를 쓰게 한다.
    public static async UniTask LoadAsync()
    {
        ServerResponse response = await ServerApi.GetAsync(Path);

        string failReason = null;
        if (response.IsSuccess)
        {
            try
            {
                UpgradeSpecTableDTO table = JsonUtility.FromJson<UpgradeSpecTableDTO>(response.Body);
                if (table == null) failReason = "응답 본문이 비어 있습니다.";
                else Specs = table.ToSpecs();
            }
            catch (Exception exception) when (exception is ArgumentException || exception is FormatException)
            {
                failReason = exception.Message;
            }
        }
        else
        {
            failReason = $"상태 코드 {response.StatusCode}";
        }

        if (failReason != null)
        {
            Specs = null;
            Debug.LogWarning($"[{nameof(UpgradeSpecLoader)}] 업그레이드 기획 값 표를 서버에서 받지 못해 SO 표를 씁니다. {failReason}");
        }
    }
}
