namespace CodeInvention.CuriosityLab.Domain.Entities
{
    public class UserRefreshToken
    {
        public int Id { get; set; }
        public string Token { get; set; }
        public DateTime ExpiresOn { get; set; }

        public virtual User User { get; set; }
    }
}
