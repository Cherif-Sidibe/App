namespace App.Repository.Impl
{
    using App.Entity;
    using App.Repository;

    public class EtudiantRepository : IEtudiantRepository
    {
        private readonly List<Etudiant> etudiants = new();

        public void Insert(Etudiant etudiant) => etudiants.Add(etudiant);

        public List<Etudiant> SelectAll() => etudiants;

        public Etudiant? SelectById(int id)=> etudiants.FirstOrDefault(e => e.Id == id);

        public void DeleteEtudiant(int id)
        {
            var etudiant = SelectById(id);
            if (etudiant != null)
            {
                etudiants.Remove(etudiant);
            }
        }
    }
}