using System;
using UnityEngine;

// 업그레이드 레벨을 PlayerPrefs에 정수로 저장하고 불러오는 저장소.
public class PlayerPrefsUpgradeRepository : IUpgradeRepository
{
    // 계정마다 따로 저장하도록 모든 키 앞에 붙이는 말. 예: {이메일}_Upgrade_ClickFlat
    private readonly string _keyPrefix;

    public PlayerPrefsUpgradeRepository(string email)
    {
        // 이메일이 없으면 어느 계정의 값인지 알 수 없으므로 만들지 않는다.
        if (string.IsNullOrEmpty(email))
        {
            throw new ArgumentException("저장소를 만들려면 로그인한 이메일이 필요합니다.", nameof(email));
        }

        // 이메일을 붙인 키 앞말을 만들어 둔다.
        _keyPrefix = $"{email}_Upgrade_";
    }

    public void Save(Upgrade upgrade)
    {
        // 기획 값은 테이블에 있으므로 레벨만 저장한다.
        PlayerPrefs.SetInt(_keyPrefix + upgrade.Type, upgrade.Level);

        // 앱이 강제 종료돼도 남도록 바로 디스크에 쓴다.
        PlayerPrefs.Save();
    }

    public Upgrade Load(UpgradeSpec spec)
    {
        // 저장된 값이 없으면 레벨 0으로 시작한다.
        int level = PlayerPrefs.GetInt(_keyPrefix + spec.Type, 0);

        // 기획에서 최대 레벨을 낮췄거나 값이 망가졌어도 쓸 수 있게 0부터 최대 레벨 사이로 맞춘다.
        level = Mathf.Clamp(level, 0, spec.MaxLevel);
        return new Upgrade(spec, level);
    }
}
