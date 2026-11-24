using UnityEngine;
using UnityEngine.InputSystem;

public class CameraZoom : MonoBehaviour
{
    [SerializeField] private Camera hlavniKamera;
    [SerializeField] private float rychlostZoomu = 5f;
    [SerializeField] private float minZoom = 2f;   // Maximální pøiblížení
    [SerializeField] private float maxZoom = 20f;  // Maximální oddálení

    private float cilovyZoom;

    private void Start()
    {
        if (hlavniKamera == null)
            hlavniKamera = Camera.main;

        // Výchozí hodnota podle aktuálního nastavení kamery
        cilovyZoom = hlavniKamera.orthographicSize;
    }

    // Automaticky voláno komponentou Player Input pro akci "Zoom"
    public void OnZoom(InputValue value)
    {
        float scroll = value.Get<float>();
        Debug.Log(scroll);

        if (scroll != 0f)
        {
            // Odeèítáme, protože scroll nahoru (kladná hodnota) zmenšuje orthographicSize (pøibližuje)
            cilovyZoom -= Mathf.Sign(scroll) * rychlostZoomu * 0.5f;
            cilovyZoom = Mathf.Clamp(cilovyZoom, minZoom, maxZoom);
        }
    }

    private void Update()
    {
        // Plynulý pøechod zoomu fungující i pøi Time.timeScale = 0
        hlavniKamera.orthographicSize = Mathf.Lerp(
            hlavniKamera.orthographicSize,
            cilovyZoom,
            Time.unscaledDeltaTime * rychlostZoomu
        );
    }
}