using System.Collections.Generic;
using UnityEngine;

public class TablaHashPersonalizada<TKey, TValue>
{
    private List<KeyValuePair<TKey, TValue>>[] buckets;
    private int capacidad;

    public TablaHashPersonalizada(int capacidad = 10)
    {
        this.capacidad = capacidad;
        buckets = new List<KeyValuePair<TKey, TValue>>[capacidad];
    }

    private int ObtenerBucket(TKey clave)
    {
        int hashCode = clave.GetHashCode();
        return Mathf.Abs(hashCode % capacidad);
    }

    public void Agregar(TKey clave, TValue valor)
    {
        int bucketIndex = ObtenerBucket(clave);

        if (buckets[bucketIndex] == null)
        {
            buckets[bucketIndex] = new List<KeyValuePair<TKey, TValue>>();
        }

        buckets[bucketIndex].Add(new KeyValuePair<TKey, TValue>(clave, valor));
        Debug.Log($"Agregado: {clave} -> {valor} (Bucket {bucketIndex})");
    }

    public bool Obtener(TKey clave, out TValue valor)
    {
        valor = default(TValue);
        int bucketIndex = ObtenerBucket(clave);

        if (buckets[bucketIndex] != null)
        {
            foreach (var par in buckets[bucketIndex])
            {
                if (par.Key.Equals(clave))
                {
                    valor = par.Value;
                    return true;
                }
            }
        }
        return false;
    }

    public void Eliminar(TKey clave)
    {
        int bucketIndex = ObtenerBucket(clave);

        if (buckets[bucketIndex] != null)
        {
            int removed = buckets[bucketIndex].RemoveAll(par => par.Key.Equals(clave));
            if (removed > 0)
            {
                Debug.Log($"Eliminado: {clave}");
            }
        }
    }

    public void MostrarDistribucion()
    {
        Debug.Log("DISTRIBUCIÓN DE BUCKETS");
        for (int i = 0; i < capacidad; i++)
        {
            int cantidad = buckets[i]?.Count ?? 0;
            Debug.Log($"Bucket {i}: {cantidad} elementos");
        }
    }
}