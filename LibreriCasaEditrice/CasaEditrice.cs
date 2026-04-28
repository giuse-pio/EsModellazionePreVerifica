using System.Security.AccessControl;

namespace LibreriaCasaEditrice

{
    public class CasaEditrice
    {
        public List<Rivista> Riviste { get; set; }
        public List<Abbonato> Abbonati { get; set; }
        public List<IstitutoDiRicerca> Istituti { get; set; }

        public List<Abbonamento> ScadenzaAbbonamentoPerMeseEAnno(int mese, int anno)
        {
            List<Abbonamento> abbonamenti = new();
            foreach (var abbonato in Abbonati)
            {
                foreach (var abb in abbonato.Abbonamenti)
                {
                    if (abb.DataFine.Month == mese && abb.DataFine.Year == anno)
                    {
                        abbonamenti.Add(abb);
                    }
                }
            }
            return abbonamenti;
        }

        public List<Abbonamento> ScadenzaAbbonamentoPerMeseEAnnoNonRinnoati(int mese, int anno)
        {
            List<Abbonamento> abbonamenti = new();
            foreach (var abbonato in Abbonati)
            {
                foreach (var abb in abbonato.Abbonamenti)
                {
                    if (abb.DataFine.Month == mese && abb.DataFine.Year == anno && !abbonato.AbbonamentoRinnovato(abb))
                    {
                        abbonamenti.Add(abb);
                    }
                }
            }

            return abbonamenti;

        }
        public float OrdiniEffettuatiDaUnIstituto(IstitutoDiRicerca istituto, int anno)
        {
            List<Ordine> ordini = new List<Ordine>();
            float somma = 0;

            foreach (var i in Istituti)
            {
                if (istituto.NomeIstituto == i.NomeIstituto)
                {
                    foreach (var ordine in ordini)
                    {
                        if (ordine.DataOrdine.Year == anno)
                        {
                            foreach (var r in ordine.Riviste)
                            {
                                somma += r.PrezzoUnitario;
                            }
                        }
                    }
                }
            }
            return somma;
        }


        public Rivista RivistaPiuCostosa()
        {
            Rivista rivista = new Rivista();
            rivista.PrezzoUnitario = 0;
            foreach (var r in Riviste)
            {
                if (r.PrezzoUnitario > rivista.PrezzoUnitario)
                {
                    rivista = r;
                }
            }
            return rivista;
        }


        public List<Rivista> ElencoRivistePerAmbito(int anno, Rivista rivistaPerAmbito)
        {
            List<Rivista> riviste = new List<Rivista>();
            foreach (var r in Riviste)
            {
                if (r.AmbitoDisciplinare == rivistaPerAmbito.AmbitoDisciplinare && r.Periodicita == anno)
                {
                    riviste.Add(r);
                }
            }
            return riviste;
        }
    }
}
