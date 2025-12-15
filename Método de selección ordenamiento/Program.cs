using System;

class Program
{
    static void Main()
    {
        int[] datos = { 7, 4, 9, 2, 6, 1 };

        Console.WriteLine("Arreglo original:");
        Mostrar(datos);

        for (int i = 0; i < datos.Length - 1; i++)
        {
            int indiceMenor = i;

            for (int j = i + 1; j < datos.Length; j++)
            {
                if (datos[j] < datos[indiceMenor])
                {
                    indiceMenor = j;
                }
            }

            int temp = datos[i];
            datos[i] = datos[indiceMenor];
            datos[indiceMenor] = temp;
        }

        Console.WriteLine("\nArreglo ordenado con selección:");
        Mostrar(datos);

        Console.ReadKey();
    }

    static void Mostrar(int[] arreglo)
    {
        foreach (int valor in arreglo)
        {
            Console.Write(valor + " ");
        }
        Console.WriteLine();
    }
}
