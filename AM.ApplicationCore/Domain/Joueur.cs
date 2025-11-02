namespace AM.ApplicationCore.Domain
{
    public class Joueur : Membre
    {
        public string Poste { get; set; } = string.Empty;
        public int NumeroMaillot { get; set; }
        public virtual ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
        public virtual ICollection<Trophee> Trophees { get; set; } = new List<Trophee>();
    }
}

