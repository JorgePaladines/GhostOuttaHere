using UnityEngine;

public class GridSpawnerTrigger : MonoBehaviour
{
    public GridGenerator GridGenerator;
    private bool _hasSpawned;

    private void OnTriggerEnter(Collider other)
    {
        if (_hasSpawned || !other.CompareTag("Player"))
        {
            return;
        }

        Debug.Log("GridSpawnerTrigger activated by " + other.name);

        SpawnNewSection();
    }

    private void SpawnNewSection()
    {
        _hasSpawned = true;
        GridGenerator.CreateAndPlaceNewSections();
        gameObject.SetActive(false);
    }
}
