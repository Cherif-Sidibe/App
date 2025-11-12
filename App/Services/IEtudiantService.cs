namespace App.Services
{
    using App.Entity;

    public interface IEtudiantService
    {
        void AjouterEtudiant(Etudiant etudiant);
        List<Etudiant> ListerEtudiants();
        void AjouterNote(int etudiantId, double note);
        List<double>? ListerNotes(int etudiantId);
        Etudiant? ObtenirMeilleurEtudiant();
        double CalculerMoyenneClasse();
        void SupprimerEtudiant(int etudiantId);
    }
}