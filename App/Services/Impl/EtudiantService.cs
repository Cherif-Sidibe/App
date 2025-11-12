namespace App.Services.Impl
{
    using App.Entity;
    using App.Repository;
    using App.Services;

    public class EtudiantService : IEtudiantService
    {
        private readonly IEtudiantRepository etudiantRepository;

        public EtudiantService(IEtudiantRepository etudiantRepository)
        {
            this.etudiantRepository = etudiantRepository;
        }

        public void AjouterEtudiant(Etudiant etudiant)
        {
            etudiantRepository.Insert(etudiant);
        }
        public List<Etudiant> ListerEtudiants() => etudiantRepository.SelectAll();

        public void AjouterNote(int etudiantId, double note)
        {
            var etudiant = etudiantRepository.SelectById(etudiantId);
            if (etudiant != null)
            {
                etudiant.AddNote(note);
            }
        }

        public List<double>? ListerNotes(int etudiantId)
        {
            var etudiant = etudiantRepository.SelectById(etudiantId);
            if (etudiant != null)
            {
                return etudiant.Notes;
            }
            return null;
        }

        public Etudiant? ObtenirMeilleurEtudiant()
        {
            return etudiantRepository.SelectAll()
                .OrderByDescending(e => e.CalculerMoyenne())
                .FirstOrDefault();
        }

        public double CalculerMoyenneClasse()
        {
            var etudiants = etudiantRepository.SelectAll();
            if (etudiants.Count == 0) return 0;
            return etudiants.Average(e => e.CalculerMoyenne());
        }

        public void SupprimerEtudiant(int etudiantId)
        {
            etudiantRepository.DeleteEtudiant(etudiantId);
        }
    }
}