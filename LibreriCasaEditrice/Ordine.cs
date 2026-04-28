namespace LibreriaCasaEditrice
{
    public class Ordine
    {
        public List<Rivista> Riviste { get; set; }
        public DateTime DataOrdine { get; set; }
        public int Quantita { get; set; }
    }
}