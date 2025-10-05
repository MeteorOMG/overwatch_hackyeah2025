using NativeWebSocket;
using System.Collections.Generic;
using System.Text;
using UnityEngine;

[System.Serializable]
public class SocketClient : MonoBehaviour
{
    private WebSocket socket;
    public bool ready;

    private List<ISocketListener> listeners = new();

    public string SOCKET_ENDPOINT;

    private async void Start() => await Connect();

    public async Awaitable Connect()
    {
        socket = new WebSocket(SOCKET_ENDPOINT);
        socket.OnMessage += OnMessage;
        socket.OnOpen += OnOpen;
        socket.OnClose += OnClose;
        socket.OnError += Socket_OnError;
        await socket.Connect();
        Debug.Log(socket.State);
    }

    private void Socket_OnError(string errorMsg)
    {
        Debug.Log(errorMsg);
    }

    private void OnMessage(byte[] data) //Can add more controll 
    {
        //string msg = Encoding.UTF8.GetString(data);
        //foreach (var listener in listeners)
        //    listener.OnMessage(msg);
    }

    private void OnOpen()
    {
        ready = true;
    }

    private void OnClose(WebSocketCloseCode closeCode)
    {
        
    }

    private void Update()
    {
        if (ready)
            socket?.DispatchMessageQueue();
    }

    public void Subscribe(ISocketListener listener) => listeners.Add(listener);
    public void Unsubscribe(ISocketListener listener) => listeners.Remove(listener);

    public async Awaitable Disconnect()
    {
        ready = false;
        await socket?.Close();
        socket = null;
    }

    public async Awaitable SendText(string text) => await socket.SendText(text);
    public async Awaitable SendByte(byte[] data) => await socket.Send(data);
}