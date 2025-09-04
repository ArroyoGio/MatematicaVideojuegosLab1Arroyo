using System;
using UnityEngine;

public class VectorR2 
{
    public float x;
    public float y;

    public VectorR2(float x, float y)
    { 
        this.x = x;
        this.y = y;
    }

    public static VectorR2 operator +(VectorR2 a, VectorR2 b)
    {
        return new VectorR2(a.x + b.x, a.y + b.y);
    }

    public static VectorR2 operator -(VectorR2 a, VectorR2 b)
    {
        return new VectorR2(a.x - b.x, a.y - b.y);
    }

    public float Magnitud()
    {
        return Mathf.Sqrt(x * x + y * y);
    }

    public VectorR2 Normalizar()
    {
        float mag = Magnitud();
        if (mag == 0)
        { 
            return new VectorR2(0, 0); 
        }
        return new VectorR2(x / mag, y / mag);
    }

    public static float ProductoPunto(VectorR2 a, VectorR2 b)
    {
        return a.x * b.x + a.y * b.y;
    }

    public static float Angulo(VectorR2 a, VectorR2 b)
    {
        float dot = ProductoPunto(a, b);
        float mags = a.Magnitud() * b.Magnitud();

        if (mags == 0)
        {
            return 0; // evitar división entre cero
        }
        return Mathf.Acos(dot / mags);
    }

    public static bool operator ==(VectorR2 a, VectorR2 b)
    {
        return a.x == b.x && a.y == b.y;
    }

    public static bool operator !=(VectorR2 a, VectorR2 b)
    {
        return !(a == b);
    }

    
}
