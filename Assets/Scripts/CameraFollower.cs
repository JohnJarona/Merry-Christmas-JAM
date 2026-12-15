using UnityEngine;

public sealed class CameraFollower : MonoBehaviour
{
    [SerializeField] private float _zOffset = -5;
    [SerializeField] private float _spd;
    [SerializeField] private bool _lockY;
    [SerializeField] private Transform _followTr;
    private void Start()
    {
        Vector3 pos = _followTr.transform.position;
        if (_lockY) pos.y = 0;
        pos.z = _zOffset;
        transform.position = pos;
    }
    private void Update()
    {
        Vector3 pos = _followTr.transform.position;
        if (_lockY) pos.y = 0;
        pos.z = _zOffset;
        transform.position = Vector3.Lerp(transform.position, pos, 1 - Mathf.Exp(-_spd * Time.deltaTime));
    }
}