using System.Text;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.Networking;

public class ThreatSender : MonoBehaviour
{
    [SerializeField] private string url;

    public async Task SendThreat(ActorDto threatDto)
    {
        UnityWebRequest request = CreateRequest(url, threatDto, "POST");
        await ProcessRequest(request);
        Debug.Log(request.downloadHandler.text);
        Debug.Log(request.result);
        ActorDto dto = JsonUtility.FromJson<ActorDto>(request.downloadHandler.text);
        threatDto.id = dto.id;
    }

    public async Task UpdateThreat(ActorDto threatDto)
    {
        UnityWebRequest request = CreateRequest($"{url}/{threatDto.id}", threatDto, "PUT");
        await ProcessRequest(request);
    }

    public async void DeleteThreat(ActorDto threatDto)
    {
        UnityWebRequest request = CreateRequest($"{url}/{threatDto.id}", threatDto, "DELETE");
        await ProcessRequest(request);
    }

    protected virtual UnityWebRequest CreateRequest(string url, object data, string requestType)
    {
        var request = new UnityWebRequest(url, requestType);
        byte[] bodyRaw = Encoding.UTF8.GetBytes(JsonUtility.ToJson(data));
        request.uploadHandler = (UploadHandler)new UploadHandlerRaw(bodyRaw);
        request.downloadHandler = (DownloadHandler)new DownloadHandlerBuffer();
        request.SetRequestHeader("Content-Type", @"application/json");

        return request;
    }

    protected virtual async Awaitable<UnityWebRequest> ProcessRequest(UnityWebRequest request)
    {
        var task = request.SendWebRequest();
        while (!task.isDone)
            await Task.Yield();

        return request;
    }

    [ContextMenu("Load")]
    async Task TestLoad()
    {
        UnityWebRequest request = CreateRequest(url, string.Empty, "GET");
        await ProcessRequest(request);

        //JArray arr = JArray.Parse(request.downloadHandler.text);
        //foreach(var elem in arr)
        //{
        //    Debug.Log(elem.ToString());
        //}

        Debug.Log(request.downloadHandler.text);
    }
}

public enum ActorType
{
    DRONE,
    ARMOR,
    INFANTRY,
}

public enum Alligment
{
    HOSTILE,
    NEUTRAL,
    UNKNOWN,
    FRIENDLY
}
