namespace AM.ApplicationCore.Domain
{
    public class Contrat
    {
        public int ContratId { get; set; }
        public DateTime DateDebut { get; set; }
        public DateTime DateFin { get; set; }
        public double Salaire { get; set; }
        public int JoueurId { get; set; }
        public virtual Joueur Joueur { get; set; } = null!;
        public int EquipeId { get; set; }
        public virtual Equipe Equipe { get; set; } = null!;
    }
}

