using TMPro;
using UnityEngine;

public class AccelData : MonoBehaviour
{
    public Transform visualizer;
    public TMP_Text text;

    private Vector3 currentGyro;
    private Vector3 targetGyro;

    Quaternion initialRotation;
    bool initialized = false;

    private void Start()
    {
        Input.gyro.enabled = true;
    }

    void Update()
    {
        if (!initialized || initialRotation == Quaternion.identity)
        {
            initialRotation = Input.gyro.attitude;
            initialized = true;
        }

        Adjust();
    }

    private void Adjust()
    {
        Quaternion current = Input.gyro.attitude;
        // Adjust for Unity coordinate system
        Quaternion adjusted = new Quaternion(current.x, current.y, -current.z, -current.w);
        // Relative rotation from starting orientation
        Quaternion relativeRotation = adjusted * Quaternion.Inverse(initialRotation);

        targetGyro = relativeRotation.eulerAngles;
        currentGyro = Vector3.Lerp(currentGyro, targetGyro, Time.deltaTime * 5f);

        Vector3 projected = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        var totalPos = transform.position + projected.normalized;

        visualizer.rotation = Quaternion.LookRotation(visualizer.position - totalPos);

        text.text = $"Adjusted {currentGyro}";
        transform.rotation = relativeRotation;
    }

    public void ResetInit()
    {
        initialized = false;
    }

    private void OnDrawGizmos()
    {
        Vector3 projected = Vector3.ProjectOnPlane(transform.forward, Vector3.up);
        var totalPos = transform.position + projected.normalized;

        visualizer.rotation = Quaternion.LookRotation(visualizer.position -  totalPos);
        Gizmos.DrawSphere(totalPos, .1f);
    }
}
