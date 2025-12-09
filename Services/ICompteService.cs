using System.Collections.Generic;
using GestionCompte.Models;

namespace GestionCompte.Services
{
    public interface ICompteService
    {
        Compte ObtenirParNumero(string numero);

        StatistiquesCompte CalculerStatistiques(Compte compte);

        IEnumerable<Transaction> ObtenirTransactions(
            Compte compte,
            string filtreType,
            int page,
            int taillePage,
            out int totalPages);
    }
}
