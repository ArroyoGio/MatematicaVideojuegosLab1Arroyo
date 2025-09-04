using Unity.Mathematics;
using UnityEngine;

public class VectorR3 
{
    public float x;
    public float y;
    public float z;

    public VectorR3(float x, float y, float z)
    {
        this.x = x;
        this.y = y;
        this.z = z;
    }

    public static VectorR3 operator +(VectorR3 a, VectorR3 b)
    {
        return new VectorR3(a.x +b.x, a.y + b.y, a.z + b.z);
    }

    public static VectorR3 operator -(VectorR3 a, VectorR3 b)
    {
        return new VectorR3(a.x - b.x, a.y - b.y, a.z - b.z);
    }

    public float Magnitud()
    {
        return math.sqrt(x*x + y*y + z*z);
    }

    public VectorR3 Normalizar()
    {
        float mag = Magnitud();
        if (mag == 0)
        {
            return new VectorR3 (0 ,0 ,0);
        }
        return new VectorR3(x/mag, y/mag, z/mag);
    }

    public static float ProductoPunto(VectorR3 a, VectorR3 b)
    {
        return a.x * b.x + a.y * b.y + a.z * b.z;
    }

    public static VectorR3 ProductoCruz(VectorR3 a, VectorR3 b)
    {
        return new VectorR3(
            a.y * b.z - a.z * b.y,
            a.z * b.x - a.x * b.z,
            a.x * b.y - a.y * b.x
        );
    }

    public static float Angulo(VectorR3 a, VectorR3 b)
    {
        float dot = ProductoPunto(a, b);
        float mags = a.Magnitud() * b.Magnitud();

        if (mags == 0)
        {
            return 0; // evitar división entre cero
        }
        return Mathf.Acos(dot / mags);
    }

    public static bool operator ==(VectorR3 a, VectorR3 b)
    {
        return a.x == b.x
            && a.y == b.y
            && a.z == b.z;
    }

    public static bool operator !=(VectorR3 a, VectorR3 b)
    {
        return !(a == b);
    }

}
