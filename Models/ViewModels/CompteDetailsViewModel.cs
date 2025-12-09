using System.Collections.Generic;

namespace GestionCompte.Models.ViewModels
{
    public class CompteDetailsViewModel
    {

        public string NumeroRecherche { get; set; }

        public Compte Compte { get; set; }

        public StatistiquesCompte Statistiques { get; set; }

        public IEnumerable<Transaction> Transactions { get; set; }

        public int PageCourante { get; set; }

        public int TotalPages { get; set; }

        public string FiltreType { get; set; }
    }
}
