using System;
using System.Collections.Generic;

namespace GestionCompte.Models
{
    public class Compte
    {
        public int Id { get; set; }

        public string Numero { get; set; } = string.Empty;

        public string Titulaire { get; set; } = string.Empty;

        public TypeCompte TypeCompte { get; set; }

        public decimal SoldeActuel { get; set; }

        public DateTime DateCreation { get; set; }

        public StatutCompte StatutCompte { get; set; }

        public DateTime? DateDeblocage { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
