using UnityEngine;

public class MapCalc : MonoBehaviour
{
    public Transform maxExtent;

    public Vector3 RecalcPosition(Vector3 localPosition)
    {
        float x = Mathf.InverseLerp(0f, maxExtent.localPosition.x, localPosition.x);
        float z = Mathf.InverseLerp(0f, maxExtent.localPosition.z, localPosition.z);

        return new Vector3(x * 100f, localPosition.y, z * 100f);
    }
}
