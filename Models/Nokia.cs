using System.Diagnostics.Contracts;

namespace DesafioPOO.Models
{
    public class Nokia : Smartphone
    {
        // TODO: Implementar as propriedades faltantes de acordo com o diagram

        public Nokia(string numero, string modelo, string imei, int memoria) : base(numero, modelo, imei, memoria)
        {
            Numero = numero;
            
        }

        public override void InstalarAplicativo(string nomeApp)
        {
           Console.WriteLine("O aplicativo Whatsapp está baixando");
            
        }
        
    }

}