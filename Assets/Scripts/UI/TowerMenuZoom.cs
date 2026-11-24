using UnityEngine;

public class RohovyObjektPodleZoomu : MonoBehaviour
{
    [Header("Nastavení pozice v rohu (Viewport: 0 až 1)")]
    // (0,0) = levý dolní, (1,1) = pravý horní, (0,1) = levý horní, (1,0) = pravý dolní
    [SerializeField] private Vector2 poziceVOkne = new Vector2(0.9f, 0.9f);

    [Header("Nastavení mìøítka")]
    [SerializeField] private float vychoziZoom = 5f; // Výchozí orthographicSize kamery

    private Camera cam;
    private Vector3 vychoziScale;

    private void Start()
    {
        cam = Camera.main;
        vychoziScale = transform.localScale;

        // Pøipojí objekt jako potomka kamery, aby s ní držel krok
        transform.SetParent(cam.transform);
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        // 1. Udržení pozice v rohu obrazovky bez ohledu na zoom a pomìr stran
        Vector3 svetovaPozice = cam.ViewportToWorldPoint(new Vector3(poziceVOkne.x, poziceVOkne.y, 10f));
        svetovaPozice.z = 0f; // Ujistíme se, že zùstane v 2D rovinì (pøípadnì upravte Z podle vrstvy)
        transform.position = svetovaPozice;

        // 2. Zvìtšování/zmenšování objektu úmìrnì k zoomu kamery
        float pomerZoomu = cam.orthographicSize / vychoziZoom;
        transform.localScale = vychoziScale * pomerZoomu;
    }
}