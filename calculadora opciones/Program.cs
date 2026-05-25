namespace calculadora_opciones
{
    internal class Program
    {
        static void Main(string[] args)
        {
            int opcion;
            decimal r;
            decimal num1Ar, num2Ar;
            do
            {
                Console.WriteLine("1.Suma");
                Console.WriteLine("1.Resta");
                Console.WriteLine("1.Multiplicacion");
                Console.WriteLine("1.Dividir");

                Console.Write("Escoge una opcion: ");
                opcion = Convert.ToInt32(Console.ReadLine());
            }
            while ((opcion < 1) || (opcion > 4));


            switch (opcion)
            {
                case 1:
                    Sumar();
                    break;

                case 2:
                    r = Restar();

                    Console.WriteLine("El resultado de la resta es: {0}", r);
                    break;

                case 3:
                    num1Ar = IngresarNumero("Ingresa el Primer Numero");
                    num2Ar = IngresarNumero("Ingresa el Segundo Numero");

                    Multiplicar(num1Ar, num2Ar);
                    break;

                case 4:
                    num1Ar = IngresarNumero("Ingresa el Primer Numero");
                    num2Ar = IngresarNumero("Ingresa el Segundo Numero");

                    r = Dividir(num1Ar, num2Ar);

                    Console.WriteLine("El resultado de la Division es: {0}", r);
                    break;

            }
        }

        static void Sumar()
        {
            decimal num1, num2, resultado;

            Console.Write("Ingresa el Primer Numero: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Ingresa el Segundo Numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            resultado = num1 + num2;

            Console.WriteLine("{0} + {1} = {2}:  ", num1, num2, resultado);
        }

        static decimal Restar()
        {
            decimal num1, num2, resultado;

            Console.Write("Ingresa el Primer Numero: ");
            num1 = Convert.ToDecimal(Console.ReadLine());

            Console.Write("Ingresa el Segundo Numero: ");
            num2 = Convert.ToDecimal(Console.ReadLine());

            resultado = num1 - num2;

            return resultado;
        }

        static void Multiplicar(decimal num1Pa, decimal num2Pa)
        {
            decimal resultado;

            resultado = num1Pa * num2Pa;

            Console.WriteLine("{0} * {1} = {2}:  ", num1Pa, num2Pa, resultado);
        }

        static decimal Dividir(decimal num1Pa, decimal num2Pa)
        {
            decimal resultado;

            if (num1Pa != 0)
            {
                resultado = num1Pa / num2Pa;
            }
            else
            {
                Console.WriteLine("No es posible dividir entre 0");
                resultado = 0;
            }

            return resultado;
            
        }
        
        static decimal IngresarNumero(string peticion)
        {
            decimal numero;

            Console.Write(peticion);

            numero = Convert.ToDecimal(Console.ReadLine());

            return numero;
        }
    }


}
