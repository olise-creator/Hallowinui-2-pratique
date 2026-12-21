using HalloWinUI.Data.Models;
using HalloWinUI.Data.Models.EnumPersonnalises;
using Microsoft.EntityFrameworkCore;

namespace HalloWinUI.Data.Data
{
    public class MaisonDataProvider : IMaisonDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public MaisonDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public Maison? GetMaisonParId(int id)
        {
            return _context.Maisons.Find(id);
        }

        public List<Maison> GetMaisons(FiltreMaisonStatut filtre)
        {
            // Q8 : on part de toutes les maisons, puis on ajoute un Where selon le filtre choisi.
            //      IQueryable : la requête n'est envoyée à la base qu'au ToList() à la fin.
            IQueryable<Maison> requete = _context.Maisons;

            if (filtre == FiltreMaisonStatut.Signalees)
            {
                requete = requete.Where(m => m.EstSignalee);
            }
            else if (filtre == FiltreMaisonStatut.NonSignalees)
            {
                requete = requete.Where(m => !m.EstSignalee);
            }
            // FiltreMaisonStatut.Toutes : aucun Where, on garde toutes les maisons

            return requete
                .OrderBy(m => m.Adresse)
                .ToList();
        }

        public void AjouterMaison(Maison maison)
        {
            _context.Maisons.Add(maison);
            _context.SaveChanges();
        }

        public void ModifierMaison(Maison maison)
        {
            // Q6 : on relit la vraie maison dans la base avec son Id.
            //      La maison reçue est une copie (celle du formulaire) : on recopie ses valeurs dans l'originale.
            Maison? maisonExistante = _context.Maisons.Find(maison.Id);

            if (maisonExistante == null)
            {
                return;
            }

            maisonExistante.Adresse = maison.Adresse;
            maisonExistante.CodePostal = maison.CodePostal;
            maisonExistante.Ville = maison.Ville;

            _context.SaveChanges();
        }

        public void SupprimerMaison(int maisonId)
        {
            // Q7 : on cherche la maison par son Id, puis on la retire.
            //      Grâce au Cascade (OnModelCreating), ses bonbons et ses visites sont supprimés aussi.
            Maison? maison = _context.Maisons.Find(maisonId);

            if (maison == null)
            {
                return;
            }

            _context.Maisons.Remove(maison);
            _context.SaveChanges();
        }

        public void MettreAJourSignalement(int maisonId, bool estSignalee)
        {
            // Q9 : on change seulement la colonne EstSignalee de la maison
            Maison? maison = _context.Maisons.Find(maisonId);

            if (maison == null)
            {
                return;
            }

            maison.EstSignalee = estSignalee;
            _context.SaveChanges();
        }
    }
}
