namespace App.Repository
{
    using App.Entity;

    public interface IEtudiantRepository
    {
        void Insert(Etudiant etudiant);
        List<Etudiant> SelectAll();
        Etudiant? SelectById(int id);
        void DeleteEtudiant(int id);
    }
}