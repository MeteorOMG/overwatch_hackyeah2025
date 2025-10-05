using System;
using UnityEngine;

public class LatLongOffsetCalculator : MonoBehaviour
{
    public static Coords startLatAndLong;
    public Coords offset;

    public Coords result;

    [ContextMenu("Test")]
    public void Test()
    {
        result = ApplyOffset(startLatAndLong, offset);
    }

    public static Coords ApplyOffset(Coords original, Coords offset)
    {
        const double earthRadius = 6378137.0; // WGS84 major axis (meters)

        double dLat = offset.lat / earthRadius;
        double dLon = offset.lon / (earthRadius * Math.Cos(Math.PI * offset.lat / 180.0));

        double newLat = original.lat + (dLat * 180.0 / Math.PI);
        double newLon = original.lon + (dLon * 180.0 / Math.PI);

        return new Coords(newLat, newLon);
    }

    [System.Serializable]
    public struct Coords
    {
        public double lat;
        public double lon;

        public Coords(double lat, double lon)
        {
            this.lat = lat;
            this.lon = lon;
        }
    }
}
