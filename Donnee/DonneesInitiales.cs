using System;
using System.Collections.Generic;
using System.Linq;
using GestionCompte.Data;
using GestionCompte.Models;

namespace GestionCompte.Donnees
{
    public static class DonneesInitiales
    {
        public static void Initialiser(GestionCompteDbContext context)
        {
            context.Database.EnsureCreated();

            if (context.Comptes.Any())
            {
                return; 
            }

            var comptes = new List<Compte>();

           
            var compte1 = new Compte
            {
                Numero = "C00123456",
                Titulaire = "Amadou Diallo",
                TypeCompte = TypeCompte.Epargne,
                DateCreation = DateUtc(2023, 3, 15),
                StatutCompte = StatutCompte.Bloque,
                DateDeblocage = DateUtc(2023, 4, 15)
            };
            AjouterTransactionsPourCompte(compte1, new[]
            {
                TupleTrans(DateUtc(2023, 3, 15), TypeTransaction.Depot,   750000m, "Dépôt initial"),
                TupleTrans(DateUtc(2023, 3, 20), TypeTransaction.Retrait, 150000m, "Paiement loyer"),
                TupleTrans(DateUtc(2023, 3, 28), TypeTransaction.Retrait, 100000m, "Retrait guichet"),
                TupleTrans(DateUtc(2023, 4, 5),  TypeTransaction.Depot,   500000m, "Virement salaire"),
                TupleTrans(DateUtc(2023, 4, 10), TypeTransaction.Depot,   250000m, "Dépôt mensuel")
            });

            comptes.Add(compte1);

           
            var compte2 = new Compte
            {
                Numero = "C00987654",
                Titulaire = "Fatou Ndiaye",
                TypeCompte = TypeCompte.Courant,
                DateCreation = DateUtc(2023, 1, 10),
                StatutCompte = StatutCompte.Actif
            };
            AjouterTransactionsPourCompte(compte2, new[]
            {
                TupleTrans(DateUtc(2023, 1, 10), TypeTransaction.Depot,   300000m, "Dépôt initial"),
                TupleTrans(DateUtc(2023, 1, 25), TypeTransaction.Depot,   200000m, "Virement salaire"),
                TupleTrans(DateUtc(2023, 2, 2),  TypeTransaction.Retrait,  50000m, "Courses"),
                TupleTrans(DateUtc(2023, 2, 15), TypeTransaction.Retrait,  80000m, "Facture électricité")
            });

            comptes.Add(compte2);

            

            context.Comptes.AddRange(comptes);
            context.SaveChanges();
        }

        

        private static DateTime DateUtc(int year, int month, int day)
        {
            return new DateTime(year, month, day, 0, 0, 0, DateTimeKind.Utc);
        }

        private static Tuple<DateTime, TypeTransaction, decimal, string> TupleTrans(
            DateTime date,
            TypeTransaction type,
            decimal montant,
            string description)
        {
            return new Tuple<DateTime, TypeTransaction, decimal, string>(date, type, montant, description);
        }

        private static void AjouterTransactionsPourCompte(
            Compte compte,
            IEnumerable<Tuple<DateTime, TypeTransaction, decimal, string>> donnees)
        {
            decimal solde = 0m;
            int compteur = 1;

            foreach (var d in donnees.OrderBy(x => x.Item1))
            {
                if (d.Item2 == TypeTransaction.Depot)
                {
                    solde += d.Item3;
                }
                else
                {
                    solde -= d.Item3;
                }

                var transaction = new Transaction
                {
                    Code = $"T{compte.Numero.Substring(1, 4)}{compteur:D3}",
                    Date = d.Item1,
                    TypeTransaction = d.Item2,
                    Montant = d.Item3,
                    SoldeApres = solde,
                    Description = d.Item4,
                    Compte = compte
                };

                compte.Transactions.Add(transaction);
                compteur++;
            }

            compte.SoldeActuel = solde;
        }
    }
}
