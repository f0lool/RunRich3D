using UnityEngine;

public class SimpleCameraTurn : MonoBehaviour
{
    [SerializeField] private Transform _player;
    [SerializeField] private Vector3 _offset = new Vector3(0, 2, -3);

    private void LateUpdate()
    {
        if (_player == null) return;

        transform.position = _player.position +
                           _player.forward * _offset.z +
                           _player.up * _offset.y;

        transform.LookAt(_player.position);
    }
}
