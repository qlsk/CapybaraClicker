using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// 업그레이드 기획 테이블로 종류마다 Upgrade를 만들어 들고, 레벨을 올리는 매니저.
public class UpgradeManager : SingletonBehaviour<UpgradeManager>
{
    [SerializeField] private UpgradeSpecTableSO _specTable;

    private readonly Dictionary<UpgradeType, Upgrade> _upgrades = new Dictionary<UpgradeType, Upgrade>();
    // 로그인한 이메일이 없을 때 돌아갈 씬 이름.
    private const string LoginSceneName = "LoginScene";

    // 로그인한 계정의 저장소. 로그인한 이메일이 없으면 만들지 않아 null이다.
    private IUpgradeRepository _repository;

    public event Action<IReadOnlyUpgrade> OnUpgradeChanged;

    // 클릭 파워: (1 + 귤 간식) × (1 + 온천 힐링 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double ClickPower =>
        (1 + _upgrades[UpgradeType.ClickFlat].Effect)
        * (1 + _upgrades[UpgradeType.ClickPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    // 자동 파워: (1 + 오리 친구) × (1 + 카피바라 모자 / 100) × (1 + 황금 카피바라 / 100). 읽을 때마다 계산한다.
    public double AutoPower =>
        (1 + _upgrades[UpgradeType.AutoFlat].Effect)
        * (1 + _upgrades[UpgradeType.AutoPercent].Effect / 100)
        * (1 + _upgrades[UpgradeType.AllPercent].Effect / 100);

    protected override void OnAwake()
    {
        // 로그인 때 서버에서 받은 기획 값 표를 쓰고, 받지 못했으면 SO 표를 쓴다.
        IReadOnlyList<UpgradeSpec> specs = UpgradeSpecLoader.Specs;
        if (specs == null)
        {
            // SO 표도 연결되지 않았으면 만들 수 없다.
            if (_specTable == null)
            {
                throw new InvalidOperationException($"{nameof(UpgradeManager)}에 업그레이드 테이블이 연결되지 않았고 서버에서 받은 표도 없습니다.");
            }

            specs = _specTable.Specs;
        }

        // 로그인한 이메일을 가져온다. LoginScene을 거치지 않았으면 AccountManager가 없다.
        AccountManager accountManager = AccountManager.Instance;
        string email = accountManager != null ? accountManager.Email : null;

        // 이메일이 있으면 그 계정의 저장소를 만들고, 없으면 경고를 남기고 LoginScene을 연다.
        if (string.IsNullOrEmpty(email))
        {
            Debug.LogWarning($"[{nameof(UpgradeManager)}] 로그인한 이메일이 없어 {LoginSceneName}을 엽니다.");
            SceneManager.LoadScene(LoginSceneName);
        }
        else
        {
            _repository = PlayerDataManager.Instance.UpgradeRepository;
        }

        // 테이블의 줄마다 저장된 레벨로 Upgrade를 불러오고, 이미 있는 종류면 겹친 것으로 적어 둔다.
        // 저장소가 없으면 씬이 바뀌기 전까지 읽혀도 되게 레벨 0으로 만든다.
        List<UpgradeType> duplicated = new List<UpgradeType>();
        foreach (UpgradeSpec spec in specs)
        {
            if (_upgrades.ContainsKey(spec.Type))
            {
                duplicated.Add(spec.Type);
                continue;
            }

            _upgrades.Add(spec.Type, _repository != null ? _repository.Load(spec) : new Upgrade(spec, 0));
        }

        // 테이블에 없는 종류를 빠진 것으로 적어 둔다.
        List<UpgradeType> missing = new List<UpgradeType>();
        foreach (UpgradeType type in Enum.GetValues(typeof(UpgradeType)))
        {
            if (!_upgrades.ContainsKey(type)) missing.Add(type);
        }

        // 빠지거나 겹친 종류가 있으면 무엇인지 적어 알린다.
        if (missing.Count > 0 || duplicated.Count > 0)
        {
            throw new InvalidOperationException(
                $"업그레이드 테이블에는 종류마다 한 줄씩 있어야 합니다. 빠진 종류: [{string.Join(", ", missing)}], 겹친 종류: [{string.Join(", ", duplicated)}]");
        }

        // 먼저 구독한 UI가 불러온 값으로 다시 그리도록 업그레이드마다 알린다.
        foreach (Upgrade upgrade in _upgrades.Values)
        {
            OnUpgradeChanged?.Invoke(upgrade);
        }
    }

    public IReadOnlyUpgrade Get(UpgradeType type)
    {
        // 종류에 맞는 업그레이드를 돌려준다.
        return _upgrades[type];
    }

    public bool TryLevelUp(UpgradeType type)
    {
        // 최대 레벨이라 오르지 않았으면 알리지 않는다.
        if (!_upgrades[type].TryLevelUp()) return false;

        // 레벨이 오른 업그레이드를 알린다.
        OnUpgradeChanged?.Invoke(_upgrades[type]);
        return true;
    }

    public void Save()
    {
        // 로그인한 계정의 저장소가 없으면 어디에도 쓰지 않는다.
        if (_repository == null) return;

        // 모든 업그레이드의 레벨을 저장소에 쓴다. 언제 부를지는 SaveManager가 정한다.
        foreach (Upgrade upgrade in _upgrades.Values)
        {
            _repository.Save(upgrade);
        }
    }
}
