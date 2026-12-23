namespace DesafioProjetoHospedagem.Models
{
    public class Reserva
    {
        private List<Pessoa> _hospedes = new();
        private int _diasReservados;

        public IReadOnlyList<Pessoa> Hospedes => _hospedes.AsReadOnly();
        public Suite Suite { get; private set; }

        public int DiasReservados
        {
            get => _diasReservados;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentOutOfRangeException(
                        nameof(value),
                        "A quantidade de dias reservados não pode ser negativa.");
                }

                _diasReservados = value;
            }
        }

        public Reserva() { }

        public Reserva(int diasReservados)
        {
            DiasReservados = diasReservados;
        }

        public void CadastrarHospedes(List<Pessoa> hospedes)
        {
            ArgumentNullException.ThrowIfNull(hospedes);

            if (hospedes.Any(h => h is null))
            {
                throw new ArgumentException("A lista de hóspedes não pode conter itens nulos.", nameof(hospedes));
            }

            if (Suite == null)
            {
                throw new InvalidOperationException("É necessário cadastrar uma suíte antes de adicionar hóspedes.");
            }

            if (Suite.Capacidade < hospedes.Count)
            {
                throw new InvalidOperationException(
                    $"A capacidade da suíte ({Suite.Capacidade}) é menor que o número de hóspedes ({hospedes.Count}).");
            }

            _hospedes = new List<Pessoa>(hospedes);
        }

        public void CadastrarSuite(Suite suite)
        {
            ArgumentNullException.ThrowIfNull(suite);

            if (_hospedes.Count > suite.Capacidade)
            {
                throw new InvalidOperationException(
                    $"A capacidade da suíte ({suite.Capacidade}) é menor que o número de hóspedes já cadastrados ({_hospedes.Count}).");
            }

            Suite = suite;
        }

        public int ObterQuantidadeHospedes()
        {
            return _hospedes.Count;
        }

        public decimal CalcularValorDiaria()
        {
            if (Suite == null)
            {
                throw new InvalidOperationException("É necessário cadastrar uma suíte antes de calcular o valor da diária.");
            }

            decimal valor = DiasReservados * Suite.ValorDiaria;

            if (DiasReservados >= 10)
            {
                valor *= 0.90m;
            }

            return valor;
        }
    }
}