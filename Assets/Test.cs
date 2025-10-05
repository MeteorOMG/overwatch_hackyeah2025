using System;
using UnityEngine;

public class Test : MonoBehaviour
{
    public ActorDto data;

    [ContextMenu("Test")]
    public void TesD()
    {
        data.id = Guid.NewGuid().ToString();
        Debug.Log(JsonUtility.ToJson(data));
    }
}