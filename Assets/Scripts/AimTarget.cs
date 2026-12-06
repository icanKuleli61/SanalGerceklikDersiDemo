using UnityEngine;

public class AimTarget : MonoBehaviour
{
    private bool isHit = false;

    public void Hit()
    {
        if (isHit) return;

        isHit = true;

        AimGameManager manager =
            FindFirstObjectByType<AimGameManager>();

        if (manager != null)
        {
            manager.TargetHit();
        }
    }
}