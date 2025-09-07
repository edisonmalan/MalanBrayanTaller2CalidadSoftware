namespace MalanBrayanTaller2.Models
{
    public class PokemonPage
    {
        public List<Pokemon> Items { get; set; } = new();
        public int Page { get; set; }
        public int PageSize { get; set; }
        public int TotalCount { get; set; }
        public string? TypeFilter { get; set; }  

        public bool HasPrev => Page > 1;
        public bool HasNext => Page * PageSize < TotalCount;
    }
}
