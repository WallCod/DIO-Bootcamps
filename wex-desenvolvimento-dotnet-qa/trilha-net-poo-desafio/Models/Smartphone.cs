namespace DesafioPOO.Models
{
    public abstract class Smartphone
    {
        public string Numero { get; set; }
        private string Modelo { get; set; }
        private string IMEI { get; set; }
        private int Memoria { get; set; }

        public Smartphone(string numero, string modelo, string imei, int memoria)
        {
            if (string.IsNullOrWhiteSpace(numero))
                throw new ArgumentException("O número do smartphone não pode ser vazio.", nameof(numero));

            if (string.IsNullOrWhiteSpace(modelo))
                throw new ArgumentException("O modelo do smartphone não pode ser vazio.", nameof(modelo));

            if (string.IsNullOrWhiteSpace(imei))
                throw new ArgumentException("O IMEI do smartphone não pode ser vazio.", nameof(imei));

            if (memoria <= 0)
                throw new ArgumentOutOfRangeException(nameof(memoria), "A memória deve ser maior que zero.");

            Numero = numero;
            Modelo = modelo;
            IMEI = imei;
            Memoria = memoria;
        }

        public void Ligar()
        {
            Console.WriteLine("Ligando...");
        }

        public void ReceberLigacao()
        {
            Console.WriteLine("Recebendo ligação...");
        }

        public abstract void InstalarAplicativo(string nomeApp);
    }
}
