using App.Entity;
using App.Services;

namespace App.Views
{
    public class ConsoleViews
    {
        private readonly IEtudiantService etudiantService;
        public ConsoleViews(IEtudiantService etudiantService)
        {
            this.etudiantService = etudiantService;
        }


        public int Menu()
        {
            Console.WriteLine("\n Que souhaitez-vous faire ?");
            Console.WriteLine("1. Ajouter un etudiant");
            Console.WriteLine("2. Afficher les Etudiant");
            Console.WriteLine("3. Ajouter une note à un etudiant");
            Console.WriteLine("4. Afficher les notes un etudiant avec l’appreciation");
            Console.WriteLine("5. Supprimer un Etudiant");
            Console.WriteLine("6. Afficher le Meilleur etudiants ");
            Console.WriteLine("7. Afficher la moyenne de la classe");
            Console.WriteLine("8. Quitter");
            Console.Write("Votre choix : ");
            int choix = int.Parse(Console.ReadLine() ?? "0");
            return choix;
        }
        public Etudiant SaisirEtudiant()
        {
            Console.WriteLine("Saisir le nom de l'etudiant : ");
            var nom = Console.ReadLine();
            Console.WriteLine("Saisir le nombre de notes à ajouter : ");
            var nombreNotes = int.Parse(Console.ReadLine() ?? "0");
            var etudiant = new Etudiant { Nom = nom ?? string.Empty };
            for (int i = 0; i < nombreNotes; i++)
            {
                Console.WriteLine($"Saisir la note {i + 1} : ");
                var note = SaisirNote();
                etudiant.AddNote(note);
            }
            return etudiant;
        }

        public double SaisirNote()
        {
            while (true)
            {
                if (double.TryParse(Console.ReadLine(), out double note) && note >= 0 && note <= 20)
                {
                    return note;
                }
                else
                {
                    Console.WriteLine("Note invalide, veuillez saisir une note entre 0 et 20.");
                }
            }
        }
        public int SaisirIdEtudiant()
        {
            Console.WriteLine("Saisir l'ID de l'etudiant : ");
            return int.Parse(Console.ReadLine() ?? "0");
        }

        public void AfficherEtudiants(List<Etudiant> etudiants)
        {
            Console.WriteLine("\nListe des Etudiants :");
            foreach (var etudiant in etudiants)
            {
                Console.WriteLine(etudiant.ToString());
            }
        }
        public void AfficherNotesEtudiant(Etudiant etudiant)
        {
            Console.WriteLine($"\nNotes de l'etudiant {etudiant.Nom} (ID: {etudiant.Id}):");
            if (etudiant.Notes.Count == 0)
            {
                Console.WriteLine("Aucune note disponible.");
            }
            else
            {
                foreach (var note in etudiant.Notes)
                {
                    Console.WriteLine($"- {note}");
                }
            }
        }

        public void Run()
        {
            int choix;
            do
            {
                choix = Menu();
                switch (choix)
                {
                    case 1:
                        Etudiant nouvelEtudiant = SaisirEtudiant();
                        etudiantService.AjouterEtudiant(nouvelEtudiant);
                        Console.WriteLine("Etudiant ajouté avec succès.");
                        break;
                    case 2:
                        var etudiants = etudiantService.ListerEtudiants();
                        AfficherEtudiants(etudiants);
                        break;
                    case 3:
                        int idPourNote = SaisirIdEtudiant();
                        double noteAAjouter = SaisirNote();
                        etudiantService.AjouterNote(idPourNote, noteAAjouter);
                        Console.WriteLine("Note ajoutée avec succès.");
                        break;
                    case 4:
                        Console.Write("Saisir l'ID de l'etudiant : ");
                        int idPourAfficherNotes = SaisirIdEtudiant();
                        var etudiantPourNotes = etudiantService.ListerEtudiants().FirstOrDefault(e => e.Id == idPourAfficherNotes);
                        if (etudiantPourNotes != null)
                        {
                            AfficherNotesEtudiant(etudiantPourNotes);
                            Console.WriteLine($"Appreciation: {etudiantPourNotes.GetAppreciation()}");
                        }
                        else
                        {
                            Console.WriteLine("Etudiant non trouvé.");
                        }
                        break;
                    case 5:
                        int idPourSuppression = SaisirIdEtudiant();
                        etudiantService.SupprimerEtudiant(idPourSuppression);
                        Console.WriteLine("Etudiant supprimé avec succès.");
                        break;
                    case 6:
                        var meilleurEtudiant = etudiantService.ObtenirMeilleurEtudiant();
                        if (meilleurEtudiant != null)
                        {
                            Console.WriteLine("Meilleur Etudiant :");
                            Console.WriteLine(meilleurEtudiant.ToString());
                        }
                        else
                        {
                            Console.WriteLine("Aucun etudiant disponible.");
                        }
                        break;
                    case 7:
                        double moyenneClasse = etudiantService.CalculerMoyenneClasse();
                        Console.WriteLine($"Moyenne de la classe : {moyenneClasse:F2}");
                        break;
                    case 8:
                        Console.WriteLine("Au revoir!");
                        break;
                    default:
                        Console.WriteLine("Choix invalide, veuillez réessayer.");
                        break;
                }
            } while (choix != 8);
        }
    }
}