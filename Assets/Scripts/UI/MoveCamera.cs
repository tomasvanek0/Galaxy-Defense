using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerMovement : MonoBehaviour
{
    [SerializeField] private float rychlost = 5f;
    private Vector2 smerPohybu;

    public void OnMove(InputValue value)
    {
        smerPohybu = value.Get<Vector2>();
    }

    private void Update()
    {
        Vector2 pohyb = new Vector3(smerPohybu.x, smerPohybu.y, 0f );
        transform.Translate(pohyb * rychlost * Time.unscaledDeltaTime);
    }
}