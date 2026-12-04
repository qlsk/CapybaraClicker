using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하고 불러오는 저장소.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    private const string KeyPrefix = "Upgrade_";

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 레벨만 저장한다.
        PlayerPrefs.SetInt(KeyPrefix + upgrade.Type, upgrade.Level);

        // 앱이 강제 종료돼도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다.
        int level = PlayerPrefs.GetInt(KeyPrefix + spec.Type, 0);

        // 기획에서 최대 레벨을 낮췄거나 값이 망가졌어도 쓸 수 있게 0부터 최대 레벨 사이로 맞춘다.
        level = Mathf.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }
}
