namespace LibreriaCasaEditrice
{
    public class Abbonato
    {
        public string Nome { get; set; }
        public string Cognome { get; set; }
        public string Numero { get; set; }
        public string Email { get; set; }
        public string Genere { get; set; }

        public List<Abbonamento> Abbonamenti { get; set; }

        public bool AbbonamentoRinnovato(Abbonamento abbonamentoRinnovato)
        {
            foreach (var abbonamneto in Abbonamenti)
            {
                if (abbonamneto.DataInizio == abbonamentoRinnovato.DataInizio)
                {
                    return true;
                }
            }
            return false;
        }
    }
}