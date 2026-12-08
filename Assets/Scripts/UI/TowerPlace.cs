using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;

public class TowerPlace : MonoBehaviour
{
    public bool buttonClicked = false;
    private GameManager gameManager;
    [SerializeField] private GameObject towerPrefab; 
    public GameObject towerPreview; 
    private Camera hlavniKamera;
    private Transform towerParrent;
    public GameObject lastTower;
    public PlaceCollision placeCollision;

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
        if (buttonClicked && towerPreview != null && Mouse.current != null)
        {
            Vector2 poziceMysi = Mouse.current.position.ReadValue();
            Vector3 poziceVeSvete = hlavniKamera.ScreenToWorldPoint(poziceMysi);
            poziceVeSvete.z = 0f;

            towerPreview.transform.position = poziceVeSvete;

            if (placeCollision != null)
            {
                placeCollision.CheckBlocked();
            }

            if (Mouse.current.leftButton.wasPressedThisFrame)
            {
                if (EventSystem.current != null && EventSystem.current.IsPointerOverGameObject())
                {
                    return;
                }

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
            towerPreview = null;
        }
    }

    public void SelectTower(GameObject tower)
    {
        if (towerPreview != null)
        {
            Destroy(towerPreview);
        }

        towerPreview = Instantiate(tower);
        placeCollision = towerPreview.GetComponentInChildren<PlaceCollision>();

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

        if (gameManager == null)
        {
            gameManager = GameManager.Instance;
        }

        if (placeCollision == null)
        {
            placeCollision = towerPreview.GetComponentInChildren<PlaceCollision>();
        }

        if (placeCollision != null && placeCollision.CheckBlocked())
        {
            Debug.Log("zde nemuzes postavit vez");
            return;
        }

        Vector3 placePosition = towerPreview.transform.position;
        lastTower = Instantiate(towerPrefab, placePosition, Quaternion.identity, towerParrent);
        Physics2D.SyncTransforms();

        // Použijeme Transform (true v závorce zajistí, že najde i neaktivní child objekty)
        if (gameManager != null)
        {
            foreach (Transform child in lastTower.GetComponentsInChildren<Transform>(true))
            {
                if (child.CompareTag("Radius"))
                {
                    gameManager.TowersRadius.Add(child.gameObject);
                }
            }
        }
    }
}