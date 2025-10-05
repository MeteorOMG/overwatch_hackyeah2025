using System;
using System.Collections;
using UnityEngine;

public class ThreatFaker : MonoBehaviour
{
    [SerializeField] private ActorType type;
    [SerializeField] private Alligment aligment;

    public ThreatSender sender;
    public MapCalc cal;

    [SerializeField] private Vector2 dimensions;
    [SerializeField] private ActorDto threat;
    [SerializeField, Range(0.1f, 5f)] private float interva = 1f;

    private Vector3 prevPosition;
    private Vector3 prevRotation;
    public bool changed;

    private async void Start()
    {
        UpdateThreat();
        Debug.Log(JsonUtility.ToJson(threat));
        await sender.SendThreat(threat);
        Check();
    }

    private async void Check()
    {
        while (true)
        {
            await Awaitable.WaitForSecondsAsync(interva);

            if (threat.id == string.Empty)
                continue;

            if (changed || prevPosition != transform.localPosition || prevRotation != transform.rotation.eulerAngles)
            {
                UpdateThreat();
                await sender.UpdateThreat(threat);
                changed = false;
                prevPosition = transform.localPosition;
                prevRotation = transform.rotation.eulerAngles;
            }
        }
    }

    private void UpdateThreat()
    {
        threat.localPosition = cal.RecalcPosition(transform.localPosition);
        threat.rotation = transform.localRotation.eulerAngles;
        threat.type = type.ToString();
        threat.alignment = aligment.ToString();
    }

    public void OnValidate()
    {
        //threat.mapCoords = new LatLongOffsetCalculator.Coords(-1, -1);
        threat.localPosition = transform.localPosition;
        changed = true;
    }

    private void OnDisable()
    {
        sender.DeleteThreat(threat);
        Debug.Log("Disable");
    }

    private void OnApplicationQuit()
    {
        sender.DeleteThreat(threat);
        Debug.Log("Disable");
    }
}
