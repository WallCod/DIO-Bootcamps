namespace DesafioPOO.Models
{
    public class Iphone : Smartphone
    {
        public Iphone(string numero, string modelo, string imei, int memoria)
            : base(numero, modelo, imei, memoria)
        {
        }

        public override void InstalarAplicativo(string nomeApp)
        {
            if (string.IsNullOrWhiteSpace(nomeApp))
                throw new ArgumentException("O nome do aplicativo não pode ser vazio.", nameof(nomeApp));

            Console.WriteLine($"Instalando o aplicativo \"{nomeApp}\" no iPhone...");
        }
    }
}
