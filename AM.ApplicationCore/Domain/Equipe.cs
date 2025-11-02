namespace AM.ApplicationCore.Domain
{
    public class Equipe
    {
        public int EquipeId { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Logo { get; set; } = string.Empty;
        public DateTime DateFondation { get; set; }
        public int EntraineurId { get; set; }
        public virtual Entraineur Entraineur { get; set; } = null!;
        public virtual ICollection<Contrat> Contrats { get; set; } = new List<Contrat>();
        public virtual ICollection<Trophee> Trophees { get; set; } = new List<Trophee>();
    }
}

