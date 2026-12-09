using UnityEngine;

// 일정 간격마다 카피바라를 자동으로 때린다.
public class AutoClicker : MonoBehaviour
{
    [SerializeField] private float _interval = 1f;

    private Capybara _capybara;
    private float _elapsed;

    private void Awake()
    {
        _capybara = FindAnyObjectByType<Capybara>();
    }

    private void Update()
    {
        // 매 프레임 자동 공격 타이머를 진행한다.
        TickAutoHit();
    }

    private void TickAutoHit()
    {
        // 때릴 카피바라가 없으면 아무것도 하지 않는다.
        if (_capybara == null)
        {
            _capybara = FindAnyObjectByType<Capybara>();
            if (_capybara == null)
            {
                return;
            }
        }

        // 지난 시간을 누적한다.
        _elapsed += Time.deltaTime;

        // 간격이 아직 지나지 않았으면 기다린다.
        if (_elapsed <= _interval)
        {
            return;
        }

        // 타이머를 초기화하고 피버 배율을 곱한 대미지로 자동 공격 정보를 만들어 카피바라를 한 번 때린다.
        _elapsed = 0f;
        double damage = UpgradeManager.Instance.AutoPower * FeverManager.Instance.DamageMultiplier;
        ClickInfo clickInfo = new ClickInfo(damage, _capybara.transform.position, ClickType.Auto);
        _capybara.Hit(clickInfo);
    }
}
