using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.InputSystem;

public class TowerPlace : MonoBehaviour
{
    public bool buttonClicked = false;
    private GameManager gameManager;
    [SerializeField] private GameObject towerPrefab; // Prefab věže, kterou chceš stavět
    public GameObject towerPreview; // Aktuální průhledný náhled u kurzoru
    private Camera hlavniKamera;
    private Transform towerParrent;
    public GameObject lastTower;


    private void Awake()
    {
        gameManager = GameManager.Instance;
    }
    private void Start()
    {
        hlavniKamera = Camera.main;
        towerParrent = GameObject.FindWithTag("TowerParrent")?.transform;
    }

    private void Update()
    {
        if (buttonClicked && towerPreview != null)
        {
            Vector2 poziceMysi = Mouse.current.position.ReadValue();
            Vector3 poziceVeSvete = hlavniKamera.ScreenToWorldPoint(poziceMysi);
            poziceVeSvete.z = 0f;

            towerPreview.transform.position = poziceVeSvete;

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                PlaceSelectedTower();
            }
        }
    }

    public void ButtonClick()
    {
        buttonClicked = !buttonClicked;

        if (buttonClicked)
        {
            SelectTower(towerPrefab);
        }
        else if (towerPreview != null)
        {
            Destroy(towerPreview);
            Destroy(lastTower);
        }
    }

    public void SelectTower(GameObject tower)
    {
        if (towerPreview != null)
        {
            Destroy(towerPreview);
        }

        towerPreview = Instantiate(tower);

        SpriteRenderer sr = towerPreview.GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            Color color = sr.color;
            color.a = 0.5f;
            sr.color = color;
        }
    }

    private void PlaceSelectedTower()
    {
        if (towerPreview == null) { return; }
        Vector3 placePosition = towerPreview.transform.position;
        lastTower = Instantiate(towerPrefab, placePosition, Quaternion.identity, towerParrent);
        // Použijeme Transform (true v závorce zajistí, že najde i neaktivní child objekty)
        foreach (Transform child in lastTower.GetComponentsInChildren<Transform>(true))
        {
            if (child.CompareTag("Radius"))
            {
                gameManager.TowersRadius.Add(child.gameObject);
            }
        }

    }
}