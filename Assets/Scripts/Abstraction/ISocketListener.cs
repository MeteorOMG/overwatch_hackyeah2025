using UnityEngine;

public interface ISocketListener
{
    void OnMessage(string msg);
}
