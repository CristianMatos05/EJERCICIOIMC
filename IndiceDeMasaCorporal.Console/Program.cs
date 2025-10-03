

using System.Linq.Expressions;

//REALIZAMOS UNA CLASE PARA ORGANIZAR TODO RELACIONADO AL USUARIO

//DATOS DEL USUARIO
class USUARIOS
{
    public double PESO;
    public double ALTURA;

 //CONSTRUCTOR
   public USUARIOS(double peso, double altura)
    {
        PESO = peso;
        ALTURA = altura;
    }


    //Datos temporales necesarios para realizar el procedimiento o cálculo a resolver.
    public double RESULTADOIDM()
    {

        return PESO / (ALTURA * ALTURA);

    }

    //Método para obtener un resultado
    // Datos de salida que debera entregar el programa al usuario.
    void Desarrollo()
    {
        double IDM = RESULTADOIDM();

        if (IDM < 18.5)
        {

            Console.WriteLine("Su Indice De Masa Corporal es de: " + IDM);
            Console.WriteLine();
            Console.WriteLine("SE CLASIFICA SU ESTADO NUTRICIONAL COMO: PESO BAJO");
        }

        else if (IDM >= 18.5 && IDM < 25)
        {

            Console.WriteLine("Su Indice De Masa Corporal es de: " + IDM);
            Console.WriteLine();
            Console.WriteLine("SE CLASIFICA SU ESTADO NUTRICIONAL COMO: PESO NORMAL");
        }

        else if (IDM >= 25 && IDM < 30)
        {

            Console.WriteLine("Su Indice De Masa Corporal es de: " + IDM);
            Console.WriteLine();
            Console.WriteLine("SE CLASIFICA SU ESTADO NUTRICIONAL COMO: SOBREPESO");
        }


        else if (IDM >= 30 && IDM < 40.0)
        {

            Console.WriteLine("Su Indice De Masa Corporal es de: " + IDM);
            Console.WriteLine();
            Console.WriteLine("SE CLASIFICA SU ESTADO NUTRICIONAL COMO: OBESIDAD");
        }

        else if (IDM > 40.0)
        {

            Console.WriteLine("Su Indice De Masa Corporal es de: " + IDM);
            Console.WriteLine();
            Console.WriteLine("SE CLASIFICA SU ESTADO NUTRICIONAL COMO: OBESIDAD EXTREMA");
        }


    }


    class Program
    {

        static void Main(string[] args)

        {
         
         // Datos de entrada que deberá proporcionar el usuario.
         Console.WriteLine("Ingresa su peso en Kilogramos");
         double PESO = double.Parse(Console.ReadLine());

         Console.WriteLine("Ingresa su altura en Metros");
         double ALTURA = double.Parse(Console.ReadLine());

         USUARIOS PERSONA = new USUARIOS(PESO, ALTURA);

         //Llama al metodo
         PERSONA.Desarrollo();

         
  
        }

    }

}







