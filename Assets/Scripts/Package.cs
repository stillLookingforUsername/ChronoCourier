using UnityEngine;

public class Package : MonoBehaviour
{
    public bool isHeld = false;
    public SpriteRenderer sprite;

    private void Awake()
    {
        if (sprite == null)
        {
            sprite = GetComponent<SpriteRenderer>();
        }
    }
}