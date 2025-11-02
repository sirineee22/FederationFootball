namespace AM.ApplicationCore.Domain
{
    public class Entraineur : Membre
    {
        public string Grade { get; set; } = string.Empty;
        public virtual ICollection<Equipe> Equipes { get; set; } = new List<Equipe>();
    }
}

