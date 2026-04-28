namespace LibreriaCasaEditrice
{
    public class Abbonamento
    {
        public List<Abbonato> Abbonati { get; set; }
        public string Durata { get; set; }
        public DateTime DataInizio { get; set; }
        public DateTime DataFine { get; set; }

        public string Nome { get; set; }
    }
}