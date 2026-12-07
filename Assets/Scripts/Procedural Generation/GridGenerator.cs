using System.Collections.Generic;
using UnityEngine;

public class GridGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    [SerializeField] private GameObject[] _levelPrefabs;
    [SerializeField] private GameObject _gridSpawnerTrigger;
    [SerializeField] private GameObject _boundaryWall;
    [SerializeField] private SuperBoostSpawner _superBoostSpawnerPrefab;
    private List<GameObject> _sections = new List<GameObject>();

    [Header("Spawning Details")]
    [SerializeField] private int _numStartingSections; //a section is a row of prefabs
    [SerializeField] private int _numPrefabsPerSection;
    [Tooltip("0 keeps the configured starting-section count. Set a larger value to keep a safety buffer.")]
    [SerializeField] private int _sectionsDespawnBuffer = 0;
    [SerializeField] private float _superBoostTriggerSpawnHeight = 150f;

    private int _gridCounter;
    private float _planeWidth;
    private float _planeDepth;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        CachePlaneSize();
        SpawnStartingSections();
    }

    /// <summary>
    /// Returns a random prefab from the _levelPrefabs array. This is used to spawn new sections of the grid.
    /// </summary>
    /// <returns></returns>
    private GameObject GetRandomPrefab()
    {
        Debug.Assert(_levelPrefabs.Length >= 1, "No Level Prefabs in the GridSpawner Hierarchy!");
        int rand = Random.Range(0, _levelPrefabs.Length);
        return _levelPrefabs[rand];
    }

    /// <summary>
    /// Use the first level prefab to determine the size of the plane, which is used to position new sections correctly.
    /// This assumes that all level prefabs have the same plane size.
    /// </summary>
    private void CachePlaneSize()
    {
        Renderer planeRenderer = _levelPrefabs[0].transform.Find("Plane")?.GetComponent<Renderer>();
        if (planeRenderer == null) return;

        _planeWidth = planeRenderer.bounds.size.x;
        _planeDepth = planeRenderer.bounds.size.z;
    }

    public void CreateAndPlaceNewSections()
    {
        GameObject sectionHolder = CreateSectionHolder();
        CreateGridSpawnerTrigger(sectionHolder);
        CreateBoundaryWall(sectionHolder, -_planeWidth / 2f, false);
        SpawnLevelPrefabs(sectionHolder);
        CreateBoundaryWall(sectionHolder, GetLastPrefabX(), true);
        SpawnSuperBoost(sectionHolder);

        ++_gridCounter;
        ClearOldestSection();
    }

    private GameObject CreateSectionHolder()
    {
        GameObject sectionHolder = new GameObject("Section");
        sectionHolder.transform.SetParent(transform, false);
        sectionHolder.transform.localPosition = new Vector3(0f, 0f, _planeDepth * _gridCounter);
        _sections.Add(sectionHolder);
        return sectionHolder;
    }

    private void CreateGridSpawnerTrigger(GameObject parent)
    {
        GameObject trigger = Instantiate(_gridSpawnerTrigger, parent.transform);
        trigger.transform.localPosition = new Vector3(-_planeWidth / 2f, 0f, 0f);
        trigger.GetComponent<GridSpawnerTrigger>().GridGenerator = this;
    }

    private void CreateBoundaryWall(GameObject parent, float x, bool flip)
    {
        GameObject wall = Instantiate(_boundaryWall, parent.transform);
        wall.transform.localPosition = new Vector3(x, 0f, 0f);

        if (flip)
            wall.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
    }

    private void SpawnLevelPrefabs(GameObject parent)
    {
        for (int i = 0; i < _numPrefabsPerSection; i++)
        {
            Vector3 localPosition = new Vector3(_planeWidth * i, 0f, 0f);
            GameObject levelPrefab = Instantiate(GetRandomPrefab(), parent.transform);
            levelPrefab.transform.localPosition = localPosition;
            levelPrefab.transform.localRotation = Quaternion.identity;
        }
    }

    private void SpawnSuperBoost(GameObject parent)
    {
        SuperBoostSpawner superBoostSpawner = Instantiate(_superBoostSpawnerPrefab, parent.transform);
        superBoostSpawner.SetWidth(_planeWidth * (_numPrefabsPerSection - 1));
        superBoostSpawner.SetDepth(_planeDepth);
        superBoostSpawner.UpdateColliderSize();
        superBoostSpawner.transform.localPosition = new Vector3(50f, _superBoostTriggerSpawnHeight, 0f);
    }

    private float GetLastPrefabX()
    {
        return _planeWidth * (_numPrefabsPerSection - 1) + (_planeWidth / 2f);
    }

    private void ClearOldestSection()
    {
        int maxActiveSections = _numStartingSections + _sectionsDespawnBuffer;
        while (_sections.Count > Mathf.Max(1, maxActiveSections))
        {
            Destroy(_sections[0]);
            _sections.RemoveAt(0);
        }
    }

    private void SpawnStartingSections()
    {
        for (int i = 0; i < _numStartingSections; ++i)
        {
            CreateAndPlaceNewSections();
        }
    }
}
