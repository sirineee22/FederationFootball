namespace AM.ApplicationCore.Domain
{
    public class Trophee
    {
        public int TropheeId { get; set; }
        public string TypeTrophee { get; set; } = string.Empty;
        public DateTime DateRecompense { get; set; }
        public int? EquipeId { get; set; }
        public virtual Equipe? Equipe { get; set; }
        public int? JoueurId { get; set; }
        public virtual Joueur? Joueur { get; set; }
    }
}

