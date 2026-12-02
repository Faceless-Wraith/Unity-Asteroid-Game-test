using UnityEngine;

public class Damageable : MonoBehaviour
{
    float hp;

    private void OnEnable()
    {
        hp = 100;
    }

    public bool Damage(float dmg)
    {
        if (!isActiveAndEnabled) {
            return false;
        }
        hp -= dmg;
        if (hp < 0) {
            ExplosionManager.GenerateExplosion(transform.position, transform.position.x);
            gameObject.SetActive(false);
            return true;
        }
        return false;
    }
}
