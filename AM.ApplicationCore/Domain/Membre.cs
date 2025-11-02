namespace AM.ApplicationCore.Domain
{
    public abstract class Membre
    {
        public int MembreId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public DateTime DateNaissance { get; set; }
        public string Nationalite { get; set; } = string.Empty;
    }
}

