using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading.Tasks;
using MalanBrayanTaller2.Models;
using Newtonsoft.Json;

namespace MalanBrayanTaller2.Services
{
    public class PokemonService
    {
        private readonly HttpClient _httpClient;
        private const string API_URL = "https://pokeapi.co/api/v2/";

        public PokemonService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // ---------- Detalle ----------
        public async Task<Pokemon?> GetPokemonAsync(int id)
        {
            var response = await _httpClient.GetStringAsync($"{API_URL}pokemon/{id}");
            var pokemon = JsonConvert.DeserializeObject<Pokemon>(response);
            if (pokemon != null) await FillSpeciesDataAsync(pokemon);   
            return pokemon;
        }

        public async Task<Pokemon?> GetPokemonAsync(string name)
        {
            var response = await _httpClient.GetStringAsync($"{API_URL}pokemon/{name}");
            var pokemon = JsonConvert.DeserializeObject<Pokemon>(response);
            if (pokemon != null) await FillSpeciesDataAsync(pokemon);   
            return pokemon;
        }

        // ---------- Página (20 por defecto) ----------
        public async Task<PokemonPage> GetPokemonsPageAsync(int page = 1, int pageSize = 20, string? type = null)
        {
            if (page < 1) page = 1;
            if (pageSize <= 0) pageSize = 20;

            // Caso A: sin filtro por tipo
            if (string.IsNullOrWhiteSpace(type))
            {
                var offset = (page - 1) * pageSize;
                var json = await _httpClient.GetStringAsync($"{API_URL}pokemon?limit={pageSize}&offset={offset}");
                var list = JsonConvert.DeserializeObject<PokemonAPIResponse>(json);

                var pokemons = list?.Results ?? new List<Pokemon>();

               
                foreach (var p in pokemons)
                {
                    var info = await GetPokemonAsync(p.Name);
                    if (info == null) continue;
                    p.Id = info.Id;
                    p.Height = info.Height;
                    p.Weight = info.Weight;
                    p.Sprites = info.Sprites;
                    p.Description = info.Description;  
                    p.Genus = info.Genus;
                }

                return new PokemonPage
                {
                    Items = pokemons,
                    Page = page,
                    PageSize = pageSize,
                    TotalCount = list?.Count ?? page * pageSize,
                    TypeFilter = null
                };
            }

            // Caso B: con filtro por tipo (categoría)
            var typeJson = await _httpClient.GetStringAsync($"{API_URL}type/{type.ToLower()}");
            var typeData = JsonConvert.DeserializeObject<TypeApiResponse>(typeJson) ?? new TypeApiResponse();

            var all = typeData.pokemon.Select(s => s.pokemon.name).ToList();
            var total = all.Count;

            var pageNames = all.Skip((page - 1) * pageSize).Take(pageSize).ToList();
            var items = new List<Pokemon>();
            foreach (var n in pageNames)
            {
                var info = await GetPokemonAsync(n);
                if (info != null) items.Add(info);
            }

            return new PokemonPage
            {
                Items = items,
                Page = page,
                PageSize = pageSize,
                TotalCount = total,
                TypeFilter = type
            };
        }

      
        private async Task FillSpeciesDataAsync(Pokemon p)
        {
            var json = await _httpClient.GetStringAsync($"{API_URL}pokemon-species/{p.Id}");
            var species = JsonConvert.DeserializeObject<PokemonSpeciesResponse>(json);

            var es = species?.flavor_text_entries.FirstOrDefault(f => f.language?.name == "es")?.flavor_text;
            var en = species?.flavor_text_entries.FirstOrDefault(f => f.language?.name == "en")?.flavor_text;
            p.Description = CleanFlavorText(es ?? en ?? "");

            var genusEs = species?.genera.FirstOrDefault(g => g.language?.name == "es")?.genus;
            var genusEn = species?.genera.FirstOrDefault(g => g.language?.name == "en")?.genus;
            p.Genus = genusEs ?? genusEn;
        }

        private static string CleanFlavorText(string raw)
        {
            if (string.IsNullOrWhiteSpace(raw)) return raw;
            return raw.Replace("\n", " ").Replace("\f", " ").Trim();
        }
    }
}
