// Escribir un programa en el cual: dada una lista de tres valores numéricos distintos se calcule e informe su rango de variación (debe mostrar el mayor y el menor de ellos)

using System;

namespace mayor_menor
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.Write("Ingrese numero 1: ");
            int num1 = int.Parse(Console.ReadLine());

            Console.Write("Ingrese numero 2: ");
            int num2 = int.Parse(Console.ReadLine());

            Console.Write("Ingrese numero 3: ");
            int num3 = int.Parse(Console.ReadLine());

            int mayor, menor;
            //calculo de mayor
            if (num1 > num2 && num1>num3)
            {
                mayor = num1;
            }
            else if (num2>num1 && num2>num3)
            {
                mayor = num2;
            }
            else
            {
                mayor = num3;
            }
            //calculo de menor
            if (num1 < num2 && num1<num3)
            {
                menor = num1;
            }
            else if (num2<num1 && num2<num3)
            {
                menor = num2;
            }
            else
            {
                menor = num3;
            }

            Console.WriteLine($"El numero menor es: {menor} y el mayor es: ̱{mayor}");


            Console.ReadKey();
        }
    }
}
