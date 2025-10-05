using System;
using System.Collections;
using System.IO;
using Unity.WebRTC;
using UnityEngine;

public class WebRTCStream : MonoBehaviour
{
    public SocketClient socket;
    public WebCameraStream stream;

    public RenderTexture renderTexture;

    //private RTCPeerConnection pc;
    //private VideoStreamTrack videoTrack;
    [Range(0.1f, 1f)] public float delay = .5f;

    private Texture2D tex;

    void Start()
    {
        tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
        Test();
    }

    [ContextMenu("test")]
    public async void Test()
    {
        while (true)
        {
            await Awaitable.WaitForSecondsAsync(delay);
            if (socket.ready)
                await socket.SendText(Convert.ToBase64String(stream.resultTexture.EncodeToJPG()));
        }
    }

    [ContextMenu("Send")]
    private void Send()
    {
        //tex = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
        //tex.ReadPixels(new Rect(0, 0, renderTexture.width, renderTexture.height), 0, 0);
        //tex.Apply();
        File.WriteAllText(Application.dataPath + "re.txt", Convert.ToBase64String(stream.resultTexture.EncodeToJPG()));
    }

    //IEnumerator WebRTCStart()
    //{
    //    // 1️⃣ Initialize PeerConnection
    //    var config = new RTCConfiguration
    //    {
    //        iceServers = new[] { new RTCIceServer { urls = new[] { "stun:stun.l.google.com:19302" } } }
    //    };
    //    pc = new RTCPeerConnection(ref config);

    //    // 2️⃣ Create VideoStreamTrack
    //    videoTrack = new VideoStreamTrack(renderTexture);
    //    pc.AddTrack(videoTrack);

    //    // 3️⃣ Print ICE candidates as they appear
    //    pc.OnIceCandidate = candidate =>
    //    {
    //        if (candidate != null)
    //            Debug.Log("ICE Candidate: " + candidate.Candidate);
    //    };

    //    // 4️⃣ Create Offer asynchronously
    //    var offerOp = pc.CreateOffer();
    //    yield return offerOp;

    //    if (offerOp.IsError)
    //    {
    //        Debug.LogError("CreateOffer failed: " + offerOp.Error.message);
    //        yield break;
    //    }

    //    var offerDesc = offerOp.Desc;

    //    // 5️⃣ Set local description
    //    var localOp = pc.SetLocalDescription(ref offerDesc);
    //    yield return localOp;

    //    if (localOp.IsError)
    //    {
    //        Debug.LogError("SetLocalDescription failed: " + localOp.Error.message);
    //        yield break;
    //    }

    //    Debug.Log("Offer SDP (copy to browser):\n" + offerDesc.sdp);
    //}

    //// 6️⃣ Apply remote answer SDP manually
    //public void SetRemoteSDP(string answerSDP)
    //{
    //    var desc = new RTCSessionDescription { type = RTCSdpType.Answer, sdp = answerSDP };
    //    pc.SetRemoteDescription(ref desc);
    //}

    //private void OnDestroy()
    //{
    //    videoTrack?.Dispose();
    //    pc?.Close();
    //}
}