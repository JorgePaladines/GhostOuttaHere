using UnityEngine;

public class PositionMatcher : MonoBehaviour
{
    [SerializeField] private Transform _transformToFollow;
    Vector3 _positionWithoutY;
    float offsetX;
    float offsetZ;
    private void Start()
    {
        offsetX = transform.position.x;
        offsetZ = transform.position.z;
        _positionWithoutY.y = transform.position.y;
    }
    void Update()
    {
        _positionWithoutY.x = _transformToFollow.position.x + offsetX;
        _positionWithoutY.z = _transformToFollow.position.z + offsetZ;
        transform.position = _positionWithoutY;
    }
}
