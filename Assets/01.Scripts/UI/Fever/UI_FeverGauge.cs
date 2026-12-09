using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD의 피버 게이지. FeverManager의 충전 상태를 Fill과 퍼센트 글자로, 피버 중임을 배너로 그린다.
public class UI_FeverGauge : MonoBehaviour
{
    [SerializeField] private Image _fill;
    [SerializeField] private TextMeshProUGUI _percentText;
    [SerializeField] private GameObject _banner;

    private void OnEnable()
    {
        // 피버가 바뀔 때마다 다시 그리도록 구독하고 지금 값을 바로 그린다.
        FeverManager.Instance.OnFeverChanged += Refresh;
        Refresh();
    }

    private void OnDisable()
    {
        // 씬이 내려갈 때는 FeverManager가 먼저 파괴됐을 수 있으므로 있을 때만 해제한다.
        FeverManager feverManager = FeverManager.Instance;
        if (feverManager != null) feverManager.OnFeverChanged -= Refresh;
    }

    private void Refresh()
    {
        // 충전 비율로 게이지를 채우고 퍼센트 글자를 쓴다.
        IReadOnlyFever fever = FeverManager.Instance.Fever;
        _fill.fillAmount = fever.ChargeRatio;
        _percentText.text = $"{fever.ChargePercent}%";

        // 피버 중이면 배너를 켜고 아니면 끈다.
        _banner.SetActive(fever.IsActive);
    }
}
