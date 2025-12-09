using System;

namespace GestionCompte.Models
{
    public class Transaction
    {
        public int Id { get; set; }

        public string Code { get; set; } = string.Empty;

        public DateTime Date { get; set; }

        public TypeTransaction TypeTransaction { get; set; }

        public decimal Montant { get; set; }

        public decimal SoldeApres { get; set; }

        public string Description { get; set; } = string.Empty;

        public int CompteId { get; set; }

        public Compte Compte { get; set; }
    }
}
