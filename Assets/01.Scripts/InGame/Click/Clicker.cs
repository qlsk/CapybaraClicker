using UnityEngine;
using UnityEngine.InputSystem;

// 화면을 누른 자리의 카피바라를 찾아 때리는 클래스
public class Clicker : MonoBehaviour
{
    private void Update()
    {
        // 매 프레임 클릭을 처리한다.
        HandleClick();
    }

    // 화면을 눌렀으면 그 자리의 카피바라를 때린다.
    private void HandleClick()
    {
        // 포인터가 없거나 이번 프레임에 누르지 않았으면 끝낸다.
        Pointer pointer = Pointer.current;
        if (pointer == null || !pointer.press.wasPressedThisFrame)
        {
            return;
        }

        // 누른 화면 좌표를 월드 좌표로 바꾼다.
        Vector2 screenPosition = pointer.position.ReadValue();
        Vector2 worldPosition = Camera.main.ScreenToWorldPoint(screenPosition);

        // 그 자리의 Collider2D를 찾는다.
        Collider2D hitCollider = Physics2D.OverlapPoint(worldPosition);
        if (hitCollider == null)
        {
            return;
        }

        // Collider2D에 카피바라가 붙어 있으면 피버 배율을 곱한 대미지로 클릭 정보를 만들어 때린다.
        if (hitCollider.TryGetComponent(out Capybara capybara))
        {
            double damage = UpgradeManager.Instance.ClickPower * FeverManager.Instance.DamageMultiplier;
            ClickInfo clickInfo = new ClickInfo(damage, worldPosition, ClickType.Manual);
            capybara.Hit(clickInfo);

            // 직접 눌러 맞혔으므로 대미지를 정한 뒤 피버 게이지를 채운다.
            FeverManager.Instance.Charge();
        }
    }
}
