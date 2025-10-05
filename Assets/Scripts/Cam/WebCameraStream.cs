using Unity.WebRTC;
using UnityEngine;
using UnityEngine.UI;
using static System.Net.Mime.MediaTypeNames;

public class WebCameraStream : MonoBehaviour
{
    [SerializeField] private bool useFrontCamera = true;
    [SerializeField] private RawImage previewUI;
    [SerializeField] private RenderTexture renderTexture;

    public Texture2D resultTexture;
    private WebCamTexture webcamTexture;

    public void Awake()
    {
        if (!UnityEngine.Application.HasUserAuthorization(UserAuthorization.WebCam))
        {
            Debug.Log("Requesting camera permission...");
            UnityEngine.Application.RequestUserAuthorization(UserAuthorization.WebCam);
        }

        //renderTexture.width = Screen.width;
        //renderTexture.height = Screen.height;
        resultTexture = new Texture2D(renderTexture.width, renderTexture.height, TextureFormat.RGB24, false);
    }

    void Start()
    {
        Init();

        //Debug.Log("WebRTC version OK!");
        //var config = new RTCConfiguration();
        //var pc = new RTCPeerConnection(ref config);
        //Debug.Log("Created PeerConnection successfully.");
    }

    private void Init()
    {
        WebCamDevice? selectedDevice = null;
#if UNITY_ANDROID
        selectedDevice = WebCamTexture.devices[0];  
#else
        foreach (var device in WebCamTexture.devices)
        {
            Debug.Log("DEVICE :: " + device.name);
            if (device.isFrontFacing == useFrontCamera)
            {
                selectedDevice = device;
                break;
            }
        }
#endif


        var deviceName = selectedDevice?.name;
        webcamTexture = new WebCamTexture(deviceName, renderTexture.width, renderTexture.height, 30);
        webcamTexture.Play();

        if (previewUI != null)
            previewUI.texture = renderTexture;
    }

    void Update()
    {
        if (webcamTexture == null || !webcamTexture.isPlaying)
            return;

        Graphics.Blit(webcamTexture, renderTexture);
        resultTexture = ToTexture2D(renderTexture);
    }

    public Texture2D ToTexture2D(RenderTexture rTex)
    {
        Texture2D tex = new Texture2D(rTex.width, rTex.height, TextureFormat.RGB24, false);
        var old_rt = RenderTexture.active;
        RenderTexture.active = rTex;

        tex.ReadPixels(new Rect(0, 0, rTex.width, rTex.height), 0, 0);
        tex.Apply();

        RenderTexture.active = old_rt;
        return tex;
    }
}