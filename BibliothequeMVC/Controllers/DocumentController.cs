using Microsoft.AspNetCore.Mvc;
using BibliothequeMVC.Models;

namespace BibliothequeMVC.Controllers
{
    public class DocumentController : Controller
    {
        private static List<Document> documents = new List<Document>
        {
            new Livre { Id = 1, Titre = "Titre 1", Auteur = "Auteur 1", AnneePublication = 1943, NombrePages = 96 },
            new Magazine { Id = 2, Titre = "Titre 2", Auteur = "Auteur 2", AnneePublication = 2023, NumeroEdition = 62 }
        };

        public IActionResult Index()
        {
            return View(documents);
        }

        public IActionResult Details(int id)
        {
            var document = documents.FirstOrDefault(d => d.Id == id);
            if (document == null)
            {
                return NotFound();
            }
            return View(document);
        }

        // [GET] Affiche le formulaire
        public IActionResult Ajouter()
        {
            return View();
        }

        // [POST] Reçoit le formulaire et ajoute le document à la liste
        [HttpPost]
        public IActionResult Ajouter(Livre nouveauLivre)
        {
            // générer un Id automatique
            nouveauLivre.Id = documents.Max(d => d.Id) + 1;
            documents.Add(nouveauLivre);
            return RedirectToAction("Index");
        }

        // [GET] Affiche le formulaire de modification
        public IActionResult Modifier(int id)
        {
            var doc = documents.FirstOrDefault(d => d.Id == id);
            if (doc == null || doc.GetType() != typeof(Livre))
            {
                return NotFound();
            }

            return View((Livre)doc);
        }

        // [POST] Enregistre les modifications
        [HttpPost]
        public IActionResult Modifier(Livre livreModifie)
        {
            var index = documents.FindIndex(d => d.Id == livreModifie.Id && d is Livre);
            if (index == -1)
            {
                return NotFound();
            }

            documents[index] = livreModifie;
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult Supprimer(int id)
        {
            var doc = documents.FirstOrDefault(d => d.Id == id);
            if (doc != null)
            {
                documents.Remove(doc);
            }

            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult Rechercher(string titre)
        {
            if (string.IsNullOrWhiteSpace(titre))
                return RedirectToAction("Index");

            var resultat = documents
                .Where(d => d.Titre.Contains(titre, StringComparison.OrdinalIgnoreCase))
                .ToList();

            ViewBag.Recherche = titre;
            return View("Index", resultat);
        }
    }
}
