using UnityEngine;

public static class HexMetrics
{
   
    public static float OuterRadius(float size) => size;
    public static float InnerRadius(float size) => size * Mathf.Sqrt(3f) / 2f;

   
    public static Vector3 Corner(float hexSize, bool pointyTop, int i)
    {
        float angleDeg = 60f * i + (pointyTop ? 30f : 0f);
        float a = Mathf.Deg2Rad * angleDeg;
        return new Vector3(hexSize * Mathf.Cos(a), 0f, hexSize * Mathf.Sin(a));
    }

    public static Vector3[] Corners(float hexSize, bool pointyTop)
    {
        var c = new Vector3[6];
        for (int i = 0; i < 6; i++) c[i] = Corner(hexSize, pointyTop, i);
        return c;
    }

    
    public static Vector3 Center(float hexSize, int q, int r, bool pointyTop)
    {
        if (pointyTop)
        {
           
            float x = InnerRadius(hexSize) * (2f * q + r);
            float z = OuterRadius(hexSize) * 1.5f * r;
            return new Vector3(x, 0f, z);
        }
        else
        {
            float x = OuterRadius(hexSize) * 1.5f * q;
            float z = InnerRadius(hexSize) * (2f * r + q);
            return new Vector3(x, 0f, z);
        }
    }
}
