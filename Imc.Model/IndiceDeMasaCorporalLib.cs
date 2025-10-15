namespace Imc.Model
{

    public static class IndiceDeMasaCorporalLib
    {
      public  static decimal INDICEDEMASACORPORAL(decimal peso, decimal altura)
        {
            return peso / (altura * altura);
        }

        public static string DESARROLLO(decimal imc)
        {

            if (imc < 18.5m)
            {
                return "Peso Bajo";
            }

            if (imc < 25.00m)
            {
                return "Peso Normal";
            }

            if (imc < 30.0m)
            {
                return "Sobrepeso";
            }

            if (imc < 40.0m)
            {
                return "Obesidad";
            }

            return "OBESIDAD EXTREMA";

        }

    }
}
