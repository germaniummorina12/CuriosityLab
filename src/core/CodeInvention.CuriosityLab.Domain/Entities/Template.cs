namespace CodeInvention.CuriosityLab.Domain.Entities
{
    public class Template
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string? Subject { get; set; }
        public string Body { get; set; }
        public string? Color { get; set; }
    }
}