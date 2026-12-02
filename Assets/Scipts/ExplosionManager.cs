using UnityEngine;

public class ExplosionManager : ObjectPool
{
    static ExplosionManager instance;
    protected override void Awake()
    {
        if(instance != null && instance != this)
        {
            Destroy(this);
            return;
        }

        instance = this;
        base.Awake();
    }

    public static void GenerateExplosion(Vector3 position, float radius)
    {
        if (instance == null)
        {
            return;
        }

        GameObject explosion = instance.GetObject();
        explosion.transform.position = position;
        explosion.transform.localScale = Vector3.one * radius;
        explosion.SetActive(true);
    }
}
