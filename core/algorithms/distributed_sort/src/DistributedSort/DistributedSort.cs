using System.Collections.Generic;

namespace DistributedSort;

public static class DistributedSortImpl
{
    // Maximo de un arreglo no vacio: iniciar con arr[0] y conservar el mayor
    // al recorrer los elementos restantes.
    private static int Maximum(int[] arr)
    {
        int maxValue = arr[0];
        for (int i = 1; i < arr.Length; i++)
        {
            if (arr[i] > maxValue)
            {
                maxValue = arr[i];
            }
        }
        return maxValue;
    }

    // Indice de la cubeta: calcular ((long)value * n) / ((long)maxValue + 1).
    // El resultado esta entre 0 y n - 1.
    private static int BucketIndex(int value, int n, int maxValue)
    {
        return (int)(((long)value * n) / ((long)maxValue + 1));
    }

    // Ordenar la cubeta en el sitio mediante insercion estable: desde el segundo
    // elemento, guardar la clave, desplazar los mayores e insertar en el hueco.
    private static List<int> InsertionSort(List<int> bucket)
    {
        for (int i = 1; i < bucket.Count; i++)
        {
            int key = bucket[i];
            int j = i;
            while (j > 0 && bucket[j - 1] > key)
            {
                bucket[j] = bucket[j - 1];
                j--;
            }
            bucket[j] = key;
        }
        return bucket;
    }

    // Ordenar enteros no negativos; null indica ausencia, distinto de [].
    // 1. Devolver null si arr es null y arr si tiene a lo sumo un elemento.
    // 2. Hallar Maximum, crear n cubetas independientes y distribuir cada
    //    valor con BucketIndex, usando long para evitar desbordamientos.
    // 3. Ordenar cada cubeta con InsertionSort y copiar sus valores en arr.
    // 4. Devolver el mismo arreglo. Peor caso: O(n^2) tiempo y O(n) espacio.
    public static int[]? BucketSort(int[]? arr)
    {
        if (arr == null) return null;
        int n = arr.Length;
        if (n <= 1) return arr;
        int maxValue = Maximum(arr);
        List<int>[] buckets = new List<int>[n];
        for (int i = 0; i < n; i++)
        {
            buckets[i] = new List<int>();
        }
        for (int i = 0; i < n; i++)
        {
            int index = BucketIndex(arr[i], n, maxValue);
            buckets[index].Add(arr[i]);
        }
        int pos = 0;
        for (int i = 0; i < n; i++)
        {
            InsertionSort(buckets[i]);
            foreach (int value in buckets[i])
            {
                arr[pos++] = value;
            }
        }
        return arr;
    }

    // Ordenar en el sitio mediante inserciones con brechas por mitades;
    // null indica ausencia, distinto de un arreglo vacio.
    // 1. Devolver null si arr es null y arr si tiene a lo sumo un elemento;
    //    iniciar gap = arr.Length / 2.
    // 2. Mientras gap > 0, recorrer desde gap hasta el final: guardar la clave,
    //    desplazar los valores mayores separados por gap e insertar la clave.
    // 3. Dividir gap entre 2 y repetir hasta que llegue a 0; devolver arr.
    // Peor caso: O(n^2) tiempo y O(1) espacio auxiliar.
    public static int[]? ShellSort(int[]? arr)
    {
        if (arr == null) return null;
        int n = arr.Length;
        if (n <= 1) return arr;
        int gap = n / 2;
        while (gap > 0)
        {
            for (int i = gap; i < n; i++)
            {
                int temp = arr[i];
                int j = i;
                while (j >= gap && arr[j - gap] > temp)
                {
                    arr[j] = arr[j - gap];
                    j -= gap;
                }
                arr[j] = temp;
            }
            gap /= 2;
        }
        return arr;
    }

    // Ordenar enteros no negativos por conteo estable; null indica ausencia.
    // 1. Devolver null si arr es null y arr si tiene a lo sumo un elemento.
    // 2. Hallar Maximum y calcular k = (long)maxValue + 1 sin desbordar.
    //    Crear k contadores a cero en bloques de hasta 65536 elementos, y una
    //    salida de longitud arr.Length. Asi k puede superar el limite de un
    //    solo arreglo; el almacenamiento sigue siendo proporcional a k.
    // 3. Contar cada valor usando su bloque e indice; acumular las frecuencias
    //    de izquierda a derecha conservando el total entre bloques.
    // 4. Recorrer arr de derecha a izquierda, decrementar el conteo del valor
    //    y colocarlo en la posicion resultante de la salida.
    // 5. Copiar la salida en arr y devolverlo. Para n >= 2, tiempo y espacio
    //    auxiliares O(n + k).
    public static int[]? CountingSort(int[]? arr)
    {
        if (arr == null) return null;
        int n = arr.Length;
        if (n <= 1) return arr;

        int maxValue = Maximum(arr);
        long k = (long)maxValue + 1;
        long blockSize = 65536;
        int blockCount = (int)((k - 1) / blockSize + 1);
        long[][] counts = new long[blockCount][];
        for (int block = 0; block < blockCount; block++)
        {
            long remaining = k - block * blockSize;
            counts[block] = new long[remaining < blockSize ? remaining : blockSize];
        }
        int[] output = new int[n];
        for (int i = 0; i < n; i++)
        {
            long value = arr[i];
            counts[value / blockSize][value % blockSize]++;
        }
        long total = 0;
        for (int block = 0; block < blockCount; block++)
        {
            for (int i = 0; i < counts[block].Length; i++)
            {
                total += counts[block][i];
                counts[block][i] = total;
            }
        }
        for (int i = n - 1; i >= 0; i--)
        {
            long value = arr[i];
            long[] block = counts[value / blockSize];
            int index = (int)(value % blockSize);
            block[index]--;
            output[block[index]] = arr[i];
        }
        for (int i = 0; i < n; i++)
        {
            arr[i] = output[i];
        }
        return arr;
    }

    // Pasada estable por el digito decimal (valor / exp) % 10, con exp > 0.
    // 1. Crear diez contadores a cero y una salida de longitud arr.Length.
    // 2. Contar digitos y acumular sus frecuencias de izquierda a derecha.
    // 3. Recorrer arr de derecha a izquierda, decrementar el conteo del digito
    //    y colocar cada valor en la salida. Copiar la salida en arr y devolverlo.
    private static int[] CountingSortByDigit(int[] arr, int exp)
    {
        int n = arr.Length;
        long[] counts = new long[10];
        int[] output = new int[n];
        for (int i = 0; i < n; i++)
        {
            counts[(arr[i] / exp) % 10]++;
        }
        for (int i = 1; i < 10; i++)
        {
            counts[i] += counts[i - 1];
        }
        for (int i = n - 1; i >= 0; i--)
        {
            counts[(arr[i] / exp) % 10]--;
            output[counts[(arr[i] / exp) % 10]] = arr[i];
        }
        for (int i = 0; i < n; i++)
        {
            arr[i] = output[i];
        }
        return arr;
    }

    // Ordenar enteros no negativos mediante pasadas decimales estables LSD;
    // null indica ausencia, distinto de un arreglo vacio.
    // 1. Devolver null si arr es null y arr si tiene a lo sumo un elemento.
    // 2. Hallar Maximum, iniciar exp = 1 y, mientras maxValue / exp > 0,
    //    ordenar por el digito actual con CountingSortByDigit.
    // 3. Tras cada pasada terminar si exp > maxValue / 10; de lo contrario,
    //    multiplicar exp por 10. Asi se evita desbordar la siguiente potencia.
    // 4. Devolver el arreglo ordenado. Para n >= 2 y d pasadas, tiempo
    //    O(n + d(n + 10)) y espacio auxiliar O(n + 10).
    public static int[]? RadixSort(int[]? arr)
    {
        if (arr == null) return null;
        int n = arr.Length;
        if (n <= 1) return arr;
        int maxValue = Maximum(arr);
        int exp = 1;
        while (maxValue / exp > 0)
        {
            CountingSortByDigit(arr, exp);
            if (exp > maxValue / 10) break;
            exp *= 10;
        }
        return arr;
    }
}
