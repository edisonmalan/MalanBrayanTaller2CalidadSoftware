using System.Collections.Generic;
namespace MalanBrayanTaller2.Models
{
    public class TypeApiResponse
    {
        public List<TypePokemonSlot> pokemon { get; set; } = new();
    }
    public class TypePokemonSlot
    {
        public NamedRef pokemon { get; set; } = new();
    }

    public class NamedRef
    {
        public string name { get; set; } = "";
        public string url { get; set; } = "";
    }
}
