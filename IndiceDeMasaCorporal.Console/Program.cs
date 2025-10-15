

using System.Linq.Expressions;
using Imc.Model;

Console.WriteLine("APLICACIÓN QUE CALCULA EL INDICE DE MASA CORPORAL");

            decimal peso = ReadDecimal("PROPORCIONA EL PESO EN KILOGRAMOS");


decimal altura = ReadDecimal("PORPORCIONA LA ALTURA EN METRO");


decimal imc= IndiceDeMasaCorporalLib.INDICEDEMASACORPORAL(peso , altura);

            Console.WriteLine($"EL INDICE DE MASA CORPORAL ES: {imc:F4}"); 

            Console.WriteLine("El estado nutriconal segun la oms es: " + IndiceDeMasaCorporalLib.DESARROLLO(imc));


          decimal ReadDecimal (string indicacion)

            {
                Console.WriteLine(indicacion);
                var entradaComoTexto = Console.ReadLine();
                return Convert.ToDecimal(entradaComoTexto);

            }

           

          
            


        
    









