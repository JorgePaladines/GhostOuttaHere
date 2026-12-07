using UnityEngine;

public class SuperBoostSpawner : MonoBehaviour
{
    [SerializeField] private GameObject _superBoostPrefab;
    [SerializeField] private float _spawnHeight = 35f;
    [SerializeField] private float _spawnDepth = 150f;
    private BoxCollider _boxCollider;
    private float _width;
    private float _depth;

    private void Start()
    {
        _boxCollider = GetComponent<BoxCollider>();
        _width = _boxCollider.size.x;
        _depth = _boxCollider.size.z;
    }

    public void SetWidth(float width)
    {
        _width = width;
    }

    public void SetDepth(float depth)
    {
        _depth = depth;
    }

    public void UpdateColliderSize()
    {
        if (_boxCollider != null)
        {
            _boxCollider.size = new Vector3(_width, _boxCollider.size.y, _depth);
            _boxCollider.center = new Vector3(0f, 0f, 0f);
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.TryGetComponent<Ball>(out Ball ball))
        {
            float xLimit = _width * 0.75f / 2f;

            Vector3 localSpawnPosition = new Vector3(
                Random.Range(-xLimit, xLimit),
                _spawnHeight,
                0f
            );
            Vector3 spawnPosition = transform.TransformPoint(localSpawnPosition);
            spawnPosition.z = ball.transform.position.z + _spawnDepth;

            GameObject superBoost = Instantiate(
                _superBoostPrefab,
                spawnPosition,
                Quaternion.identity
            );

            superBoost.transform.SetParent(transform);

            _boxCollider.enabled = false; // Disable the collider to prevent multiple spawns
        }
    }
}
