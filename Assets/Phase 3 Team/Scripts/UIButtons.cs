
using Unity.VisualScripting;
using UnityEditor.Build.Reporting;
using UnityEngine;
using UnityEngine.UI;

public class UIButtons : MonoBehaviour
{
     private bool isCurrentlyBuilding;
     private bool isPaused;
     private float fastForward;
     private bool isFastForwarding;
     private bool isGameEnded;
     private float defaultFixedDeltaTime;

     private GameObject selectedTower;
    [SerializeField] public GameObject buildTiles;

    public GameObject HolyTowerPrefab;
    public GameObject IceTowerPrefab;
    public GameObject MagicTowerPrefab;

    public float h_offset = 0.5f;

    public Button Extrasettingsbutton;
    public Button Extrasettingsbuttonclose;
    public GameObject Extrasettingstab;
    public Button Extrasettingspause;
    public Button Extrasettingsfastfoward;
    public Button Towerbuildbutton;
    public Button Towerbuildbuttonclose;
    public GameObject Towerbuildtab;
    public Button Towerbuildbutton1;
    public Button Towerbuildbutton2;
    public Button Towerbuildbutton3;

    public float TowerBuildTracker;




    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Button Extrasettingsbutton = gameObject.GetComponent<Button>();
        Extrasettingsbutton.onClick.AddListener(OpenSettings);

        Button Extrasettingsbuttonclose = gameObject.GetComponent<Button>();
        Extrasettingsbutton.onClick.AddListener(CloseSettings);

        Button Extrasettingspause = gameObject.GetComponent<Button>();
        Extrasettingspause.onClick.AddListener(Pause);

        Button Extrasettingsfastfoward = gameObject.GetComponent<Button>();
        Extrasettingsfastfoward.onClick.AddListener(FastForward);

        Button Towerbuildbutton = gameObject.GetComponent<Button>();
        Towerbuildbutton.onClick.AddListener(OpenTowerTab);

        Button Towerbuildbuttonclose = gameObject.GetComponent<Button>();
        Towerbuildbutton.onClick.AddListener(CloseTowerTab);

        Button Towerbuildbutton1 = gameObject.GetComponent<Button>();
        Towerbuildbutton1.onClick.AddListener(PlaceTower1);

        Button Towerbuildbutton2 = gameObject.GetComponent<Button>();
        Towerbuildbutton2.onClick.AddListener(PlaceTower2);

        Button Towerbuildbutton3 = gameObject.GetComponent<Button>();
        Towerbuildbutton3.onClick.AddListener(PlaceTower3);

        Extrasettingstab.SetActive(false);
        Towerbuildtab.SetActive(false);

        selectedTower = HolyTowerPrefab;

    }

    // Update is called once per frame
    void Update()
    {

        if (TowerBuildTracker == 1)
        {
            selectedTower = HolyTowerPrefab;
        }

        if (TowerBuildTracker == 2)
        {
            selectedTower = IceTowerPrefab;
        }

        if (TowerBuildTracker == 3)
        {
            selectedTower = MagicTowerPrefab;
        }

    }

    public void OpenSettings()
    {
        Extrasettingstab.SetActive(true);
        Debug.Log("Settings Open");
    }

    public void CloseSettings()
    {
        Extrasettingstab.SetActive(false);
        Debug.Log("Settings Closed");
    }

    public void Pause()
    {
        if (isGameEnded)
            return;

        if (!Input.GetKeyDown(KeyCode.Escape))
            return;

        isPaused = !isPaused;

        if (isPaused)
        {
            Time.timeScale = 0f;
            Debug.Log("Pause");
        }
        else
        {
            Time.timeScale = isFastForwarding ? fastForward : 1f;
            Debug.Log("Continues");
        }
    }

    public void FastForward()
    {
        if (isGameEnded)
            return;

        if (!Input.GetKeyDown(KeyCode.F) || isPaused)
            return;

        isFastForwarding = !isFastForwarding;
        Time.timeScale = isFastForwarding ? fastForward : 1f;
        Time.fixedDeltaTime = defaultFixedDeltaTime * Time.timeScale;

        Debug.Log(isFastForwarding ? "Fast Forward" : "Normal Speed");
    }


    public void OpenTowerTab()
    {
        Towerbuildtab.SetActive(true);
        Debug.Log("Tower Tab Open");
    }

    public void CloseTowerTab()
    {
        Towerbuildtab.SetActive(false);
        Debug.Log("Tower Tab Close");
    }

    public void PlaceTower1()
    {
        Towerbuildtab.SetActive(false);
        Debug.Log("Tower 1 Placement");
        TowerBuildTracker = 1;

        isCurrentlyBuilding = true;
        selectedTower = HolyTowerPrefab;
        Debug.Log("Selected Standard Tower");
        buildTiles.SetActive(true);
    }

    public void PlaceTower2()
    {
        Towerbuildtab.SetActive(false);
        Debug.Log("Tower 2 Placement");
        TowerBuildTracker = 2;

        isCurrentlyBuilding = true;
        selectedTower = IceTowerPrefab;
        Debug.Log("Selected Slow Tower");
        buildTiles.SetActive(true);
    }

    public void PlaceTower3()
    {
        Towerbuildtab.SetActive(false);
        Debug.Log("Tower 3 Placement");
        TowerBuildTracker = 3;

        isCurrentlyBuilding = true;
        selectedTower = MagicTowerPrefab;
        Debug.Log("Selected Advanced Tower");
        buildTiles.SetActive(true);
    }

    public bool BuildTower(Vector3 position, BuildTile tile)
    {
        if (selectedTower == null)
        {
            Debug.Log("Please select a tower first!");
            return false;
        }

        Towers towerData = selectedTower.GetComponent<Towers>();

        if (towerData == null)
        {
            Debug.LogError("Selected tower does not have a Towers component!");
            return false;
        }

        // Check if the tower exceeds available efficiency.
        if (GameManager.Instance.currentEfficiency + towerData.efficiencyCost >
            GameManager.Instance.maxEfficiency)
        {
            Debug.Log("Not enough efficiency!");
            return false;
        }

        // Spawn the selected tower.

        //Height offset add
        position = new Vector2(position.x, position.y + h_offset);

        GameObject newTower = Instantiate(selectedTower, position, Quaternion.identity);

        // Get the existing Towers component.
        Towers newTowerScript = newTower.GetComponent<Towers>();

        // Register efficiency before placing the tower.
        if (newTowerScript == null || !newTowerScript.RegisterEfficiency())
        {
            Destroy(newTower);
            return false;
        }

        // Assign tower to its build tile.
        tile.SetTower(newTower);
        newTowerScript.SetBuildTile(tile);

        buildTiles.SetActive(false);

        Debug.Log("Tower built!");
        isCurrentlyBuilding = false;
        return true;
    }

    public bool IsCurrentlyBuilding => isCurrentlyBuilding;


}
