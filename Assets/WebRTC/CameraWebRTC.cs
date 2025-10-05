//using UnityEngine;
//using Unity.WebRTC;
//using System.Collections;
//using UnityEngine.UI;

//public class CameraWebRTC : MonoBehaviour
//{
//    [Header("UI")]
//    public RawImage previewImage;
//    public string signalingUrl = "ws://localhost:3000";

//    RTCPeerConnection pc;
//    VideoStreamTrack videoTrack;
//    WebCamTexture webcamTex;
//    RenderTexture sendRT;

//    void Start()
//    {
//        WebRTC.Initialize(); // initialize plugin
//        StartCoroutine(StartCameraAndConnect());
//    }

//    IEnumerator StartCameraAndConnect()
//    {
//        // 1) Start webcam
//        if (WebCamTexture.devices.Length == 0)
//        {
//            Debug.LogError("No camera found");
//            yield break;
//        }

//        webcamTex = new WebCamTexture();
//        webcamTex.Play();
//        if (previewImage) previewImage.texture = webcamTex;

//        // 2) Create a RenderTexture to feed VideoStreamTrack (better performance/control)
//        sendRT = new RenderTexture(webcamTex.width > 0 ? webcamTex.width : 640,
//                                   webcamTex.height > 0 ? webcamTex.height : 480, 0);
//        sendRT.Create();

//        // Wait a bit for the camera to start
//        yield return new WaitForSeconds(0.2f);

//        // 3) Create PeerConnection
//        var config = new RTCConfiguration { iceServers = new[] { new RTCIceServer { urls = new[] { "stun:stun.l.google.com:19302" } } } };
//        pc = new RTCPeerConnection(ref config);
//        pc.OnIceCandidate = candidate =>
//        {
//            // send ICE candidate to signaling server
//            var msg = JsonUtility.ToJson(new { type = "ice", candidate = candidate.ToJson() });
//            SendSignaling(msg);
//        };

//        // 4) Create VideoStreamTrack from RenderTexture
//        // We'll blit the WebCamTexture into the RenderTexture every frame
//        videoTrack = new VideoStreamTrack("camera", sendRT);
//        var sender = pc.AddTrack(videoTrack);

//        // optional: change bitrate, enc params using sender.SetParameters(...)

//        // 5) connect to signaling server
//        ConnectSignaler();

//        // Offer creation later once signaling handshake is ready
//    }

//    void Update()
//    {
//        if (webcamTex != null && sendRT != null)
//        {
//            Graphics.Blit(webcamTex, sendRT);
//        }
//    }

//    async void ConnectSignaler()
//    {
//        // Replace with your WebSocket client init.
//        // When connected, create offer:
//        pc.OnIceConnectionChange = state => Debug.Log("ICE state: " + state);
//        pc.OnConnectionStateChange = state => Debug.Log("PC state: " + state);

//        // Make offer
//        var op = pc.CreateOffer();
//        yield return op; // in coroutine you'd wait; here keep it conceptual

//        if (op.IsError)
//        {
//            Debug.LogError(op.Error.message);
//            return;
//        }
//        var desc = op.Desc;
//        var setLocalOp = pc.SetLocalDescription(ref desc);
//        yield return setLocalOp;
//        SendSignaling(JsonUtility.ToJson(new { type = "offer", sdp = desc.sdp }));
//    }

//    void SendSignaling(string json)
//    {
//        // send json via your chosen websocket lib
//        // pseudo: webSocket.Send(json);
//    }

//    // Call this when you get an "answer" from the signaling server
//    public IEnumerator OnReceivedAnswer(string sdp)
//    {
//        var desc = new RTCSessionDescription { type = RTCSdpType.Answer, sdp = sdp };
//        var opSet = pc.SetRemoteDescription(ref desc);
//        yield return opSet;
//    }

//    // Call this when you receive a remote ICE candidate
//    public void OnReceivedIce(string candidateJson)
//    {
//        var ice = JsonUtility.FromJson<RTCIceCandidateInit>(candidateJson);
//        pc.AddIceCandidate(new RTCIceCandidate(new RTCIceCandidateInit
//        {
//            candidate = ice.candidate,
//            sdpMid = ice.sdpMid,
//            sdpMLineIndex = ice.sdpMLineIndex
//        }));
//    }

//    void OnDestroy()
//    {
//        videoTrack?.Dispose();
//        pc?.Close();
//        WebRTC.Dispose();
//    }
//}