using System;

namespace GestionCompte.Models
{
    public class StatistiquesCompte
    {
        public decimal TotalDepots { get; set; }
        public decimal TotalRetraits { get; set; }
        public int NombreTransactions { get; set; }
        public DateTime? DateDerniereTransaction { get; set; }
    }
}
