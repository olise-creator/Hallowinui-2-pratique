using HalloWinUI.Data.Models;

namespace HalloWinUI.Data.Data
{
    public class VisiteDataProvider : IVisiteDataProvider
    {
        private readonly HalloWinUIDbContext _context;

        public VisiteDataProvider(HalloWinUIDbContext context)
        {
            _context = context;
        }

        public List<(Maison Maison, DateTime DateVisite)> GetMaisonsVisiteesParEnfant(int enfantId)
        {
            // TODO: Indice
            //.Select(v => new
            //    {
            //        Maison = v.Maison,
            //        DateVisite = v.DateVisite
            //    })
            _context.Visites.Where(v => v.Enfant.Id == enfantId).Select(v => new
            {
                Maison = v.Maison,
                DateVisite = v.DateVisite
            }).ToList();

            return _context.Visites
    .Where(v => v.EnfantId == enfantId)           // seulement les visites de cet enfant
    .OrderBy(v => v.DateVisite)
    .Select(v => new { v.Maison, v.DateVisite })  // objet anonyme : EF sait le traduire en SQL
    .AsEnumerable()                               // la suite se fait en C#, plus dans la base
    .Select(x => (x.Maison!, x.DateVisite))       // on transforme en tuple
    .ToList();

            throw new NotImplementedException();
        }
    }
}
