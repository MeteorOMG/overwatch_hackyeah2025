using UnityEngine;
using static LatLongOffsetCalculator;

[System.Serializable]
public class ActorDto
{
    public string id;
    public string alignment;
    public Coords mapCoords;
    public Vector3 localPosition;
    public Vector3 rotation;
    public string type;
}

[System.Serializable]
public class ActorHandler
{
    public ActorDto[] actors;
}