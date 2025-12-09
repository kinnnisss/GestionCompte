using System;
using System.Collections.Generic;
using System.Linq;
using GestionCompte.Data;
using GestionCompte.Models;
using Microsoft.EntityFrameworkCore;

namespace GestionCompte.Services
{
    public class CompteService : ICompteService
    {
        private readonly GestionCompteDbContext _context;

        public CompteService(GestionCompteDbContext context)
        {
            _context = context;
        }

        public Compte ObtenirParNumero(string numero)
        {
            if (string.IsNullOrWhiteSpace(numero))
            {
                return null;
            }

            return _context.Comptes
                .Include(c => c.Transactions)
                .FirstOrDefault(c => c.Numero == numero);
        }

        public StatistiquesCompte CalculerStatistiques(Compte compte)
        {
            var stats = new StatistiquesCompte();

            if (compte == null || compte.Transactions == null || !compte.Transactions.Any())
            {
                return stats;
            }

            stats.TotalDepots = compte.Transactions
                .Where(t => t.TypeTransaction == TypeTransaction.Depot)
                .Sum(t => t.Montant);

            stats.TotalRetraits = compte.Transactions
                .Where(t => t.TypeTransaction == TypeTransaction.Retrait)
                .Sum(t => t.Montant);

            stats.NombreTransactions = compte.Transactions.Count;

            stats.DateDerniereTransaction = compte.Transactions
                .Max(t => (DateTime?)t.Date);

            return stats;
        }

        public IEnumerable<Transaction> ObtenirTransactions(
            Compte compte,
            string filtreType,
            int page,
            int taillePage,
            out int totalPages)
        {
            totalPages = 0;

            if (compte == null)
            {
                return Enumerable.Empty<Transaction>();
            }

            IQueryable<Transaction> requete = _context.Transactions
                .Where(t => t.CompteId == compte.Id)
                .OrderByDescending(t => t.Date)
                .ThenByDescending(t => t.Id);

            if (!string.IsNullOrWhiteSpace(filtreType))
            {
                if (filtreType.Equals("Depot", StringComparison.OrdinalIgnoreCase))
                {
                    requete = requete.Where(t => t.TypeTransaction == TypeTransaction.Depot);
                }
                else if (filtreType.Equals("Retrait", StringComparison.OrdinalIgnoreCase))
                {
                    requete = requete.Where(t => t.TypeTransaction == TypeTransaction.Retrait);
                }
            }

            int totalElements = requete.Count();

            if (taillePage <= 0)
            {
                taillePage = 5;
            }

            totalPages = (int)Math.Ceiling(totalElements / (double)taillePage);

            if (page <= 0)
            {
                page = 1;
            }

            if (totalPages > 0 && page > totalPages)
            {
                page = totalPages;
            }

            return requete
                .Skip((page - 1) * taillePage)
                .Take(taillePage)
                .ToList();
        }
    }
}
