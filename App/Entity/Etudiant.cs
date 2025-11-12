namespace App.Entity
{
    public class Etudiant
    {
        private static int compteurId = 0;
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public List<double> Notes { get; set; } = new();

        public Etudiant()
        {
            Id = ++compteurId;
        }

        public void AddNote(double note)
        {
            Notes.Add(note);
        }

        public double CalculerMoyenne()
        {
            if (Notes.Count == 0) return 0;
            return Notes.Average();
        }

        public string GetAppreciation()
        {
            double moyenne = CalculerMoyenne();
            if (moyenne >= 16) return "Excellent";
            if (moyenne >= 14) return "Très Bien";
            if (moyenne >= 12) return "Bien";
            if (moyenne >= 10) return "Passable";
            return "Insuffisant";
        }

        public override string ToString()
        {
            return $"ID: {Id}, Nom: {Nom}, Moyenne: {CalculerMoyenne():F2} , Appreciation: {GetAppreciation()}";
        }
    }
}