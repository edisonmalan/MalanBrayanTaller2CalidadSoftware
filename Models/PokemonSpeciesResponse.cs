using System.Collections.Generic;
namespace MalanBrayanTaller2.Models
{
    public class PokemonSpeciesResponse
    {
        public List<FlavorTextEntry> flavor_text_entries { get; set; } = new();
        public List<GenusEntry> genera { get; set; } = new();
    }
    public class FlavorTextEntry
    {
        public string flavor_text { get; set; } = "";
        public NamedLang language { get; set; } = new();
    }

    public class GenusEntry
    {
        public string genus { get; set; } = "";
        public NamedLang language { get; set; } = new();
    }

    public class NamedLang { public string name { get; set; } = ""; }
}
