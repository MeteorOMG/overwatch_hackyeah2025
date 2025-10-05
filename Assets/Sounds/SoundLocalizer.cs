using UnityEngine;

[ExecuteAlways]
public class SoundLocalizer : MonoBehaviour
{
    [SerializeField] private AudioSource source;

    [SerializeField] private Transform target;
    [Range(-1f, 1f)] public float dot;

    public Vector3 cross;
    public bool left;
    public float angle;

    private void Update()
    {
        dot = Vector3.Dot(transform.forward, (transform.position - target.position).normalized);

        cross = Vector3.Cross(transform.forward, (transform.position - target.position).normalized);
        left = cross.y > 0;

        angle = Vector3.Angle(transform.forward, (transform.position - target.position).normalized);
    }
}
