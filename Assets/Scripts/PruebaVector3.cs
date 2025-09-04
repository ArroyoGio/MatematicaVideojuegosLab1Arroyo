using UnityEngine;

public class PruebaVector3 : MonoBehaviour
{
    void Start()
    {
        VectorR3 v1 = new VectorR3(3, 4, 12);
        VectorR3 v2 = new VectorR3(1, 2, 2);

        Debug.Log("Magnitud de v1 = " + v1.Magnitud());

        Debug.Log("Normalizado de v1 = " + v1.Normalizar());

        Debug.Log("Suma v1 + v2 = " + (v1 + v2));

        Debug.Log("Resta v1 - v2 = " + (v1 - v2));

        Debug.Log("Producto punto = " + VectorR3.ProductoPunto(v1, v2));

        Debug.Log("Producto cruz = " + VectorR3.ProductoCruz(v1, v2));

        Debug.Log("Ángulo entre v1 y v2 = " + VectorR3.Angulo(v1, v2) * Mathf.Rad2Deg + " grados");

        Debug.Log("¿v1 == v2? " + (v1 == v2));
    }

}
