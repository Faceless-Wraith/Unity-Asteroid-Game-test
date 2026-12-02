using Unity.Collections.LowLevel.Unsafe;
using UnityEngine;

public class FadeSprite : MonoBehaviour
{
    [SerializeField] SpriteRenderer sprite;
    [SerializeField] float fadeSpeed = 5;
    [Tooltip("Turn off the script when sprite transparency is zero.")]
    [SerializeField] bool autoOff = true;

    float target;
    private void Update()
    {
        float newValue = Mathf.MoveTowards(sprite.color.a, target, fadeSpeed * Time.deltaTime);
        SetTrancparency(newValue);
        if (autoOff && sprite.color.a == 0)
        {
            enabled = false;
        }
    }

    public void SetSpriteTransparencyValue(float value)
    {
        if (autoOff && enabled == false)
        {
            enabled = true;
        }
        SetTrancparency(value);
    }

    public void SetTransparcenyTarget(float value)
    {
        if (autoOff && enabled == false)
        {
            enabled = true;
        }
        target = value;
    }

    void SetTrancparency(float value)
    {
        sprite.color = new Color(sprite.color.r, sprite.color.g, sprite.color.b, value);
    }

    private void OnDisable()
    {
        SetTrancparency(0);
    }
}
