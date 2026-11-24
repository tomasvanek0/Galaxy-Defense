using UnityEngine;

public class PlanetOrbits : MonoBehaviour
{
    public Transform center;
    public float speed;
    public float radius;

    void Update()
    {
        Vector2 centerLocalPos = center.localPosition;

        Vector2 offset = (Vector2)transform.localPosition - centerLocalPos;

        float angle = speed * Mathf.Deg2Rad * Time.deltaTime;

        Vector2 newOffset = new Vector2(
            offset.x * Mathf.Cos(angle) - offset.y * Mathf.Sin(angle),
            offset.x * Mathf.Sin(angle) + offset.y * Mathf.Cos(angle)
        );

        
        transform.localPosition = centerLocalPos + newOffset;
    }
}