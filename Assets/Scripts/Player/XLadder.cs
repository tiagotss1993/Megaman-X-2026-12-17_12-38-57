
using UnityEngine;

[RequireComponent(typeof(BoxCollider2D))]
public class XLadder : MonoBehaviour
{
    private BoxCollider2D ladderCollider;

    public Bounds Bounds => ladderCollider.bounds;

    private void Awake()
    {
        ladderCollider = GetComponent<BoxCollider2D>();
    }

    public bool Contains(Bounds playerBounds)
    {
        return ladderCollider.bounds.Intersects(playerBounds);
    }

    private void OnValidate()
    {
        BoxCollider2D col = GetComponent<BoxCollider2D>();

        if (col != null)
            col.isTrigger = true;
    }
}
