using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float rychlost = 5f;

    [Header("Hranice pohybu")]
    [SerializeField] private Vector2 minHranice = new Vector2(-8f, -4f);
    [SerializeField] private Vector2 maxHranice = new Vector2(8f, 4f);

    private Vector2 smerPohybu;

    public void OnMove(InputValue value)
    {
        smerPohybu = value.Get<Vector2>();
    }

    private void Update()
    {
        // Výpočet nové pozice
        Vector3 novaPozice = transform.position + new Vector3(smerPohybu.x, smerPohybu.y, 0f) * rychlost * Time.unscaledDeltaTime;

        // Omezení pozice v rámci nastavených hranic
        novaPozice.x = Mathf.Clamp(novaPozice.x, minHranice.x, maxHranice.x);
        novaPozice.y = Mathf.Clamp(novaPozice.y, minHranice.y, maxHranice.y);

        // Aplikace nové pozice
        transform.position = novaPozice;
    }

    
}