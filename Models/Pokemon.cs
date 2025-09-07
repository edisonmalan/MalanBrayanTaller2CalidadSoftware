namespace MalanBrayanTaller2.Models
{
    public class Pokemon
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public decimal Height { get; set; }
        public decimal Weight { get; set; }
        public Sprites Sprites { get; set; }
        public string Url { get; set; }
     
        public string? Description { get; set; }
        public string? Genus { get; set; }
    }
}
