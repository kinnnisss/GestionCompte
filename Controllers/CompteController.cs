using GestionCompte.Models.ViewModels;
using GestionCompte.Services;
using Microsoft.AspNetCore.Mvc;

namespace GestionCompte.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;

        public CompteController(ICompteService compteService)
        {
            _compteService = compteService;
        }

        public IActionResult Details(string numero, string type, int page = 1)
        {
            var viewModel = new CompteDetailsViewModel
            {
                NumeroRecherche = numero,
                PageCourante = page,
                FiltreType = type
            };

            if (!string.IsNullOrWhiteSpace(numero))
            {
                var compte = _compteService.ObtenirParNumero(numero);

                if (compte == null)
                {
                    ViewBag.MessageErreur = "Aucun compte trouvé pour ce numéro.";
                    return View(viewModel);
                }

                viewModel.Compte = compte;
                viewModel.Statistiques = _compteService.CalculerStatistiques(compte);

                int totalPages;
                viewModel.Transactions = _compteService.ObtenirTransactions(
                    compte,
                    type,
                    page,
                    3,
                    out totalPages);

                viewModel.TotalPages = totalPages;
            }

            return View(viewModel);
        }
    }
}
