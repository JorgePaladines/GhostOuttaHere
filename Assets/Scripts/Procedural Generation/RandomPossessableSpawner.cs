using UnityEngine;

public class RandomPossessableSpawner : MonoBehaviour
{
    [SerializeField] private Object[] _prefabsToSpawn;

    private Object GetRandomPrefab()
    {
        Debug.Assert(_prefabsToSpawn.Length >= 1, "No Prefabs in the RandomPossessableSpawner");
        int rand = Random.Range(0, _prefabsToSpawn.Length);
        return _prefabsToSpawn[rand];
    }

    private void Start()
    {
        Instantiate(GetRandomPrefab(), transform);
    }
}
