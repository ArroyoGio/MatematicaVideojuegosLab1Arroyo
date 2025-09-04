using UnityEngine;

public class PruebaVector : MonoBehaviour
{
    private void Start()
    {
        VectorR2 v1 = new VectorR2(3, 4);
        VectorR2 v2 = new VectorR2(1, 2);

        Debug.Log("v1 = " + v1.x + ", " + v1.y);
        Debug.Log("v2 = " + v2.x + ", " + v2.y);

        VectorR2 suma = v1 + v2;
        Debug.Log("Suma = " + suma.x + ", " + suma.y);

        VectorR2 resta = v1 - v2;
        Debug.Log("Resta = " + resta.x + ", " + resta.y);

        Debug.Log("Magnitud de v1 = " + v1.Magnitud());

        VectorR2 normalizado = v1.Normalizar();
        Debug.Log("Normalizado v1 = " + normalizado.x + ", " + normalizado.y);

        Debug.Log("Producto punto = " + VectorR2.ProductoPunto(v1, v2));

        Debug.Log("Ángulo entre v1 y v2 (rad) = " + VectorR2.Angulo(v1, v2));

        Debug.Log("¿Son iguales v1 y v2? " + (v1 == v2));
    }
}
