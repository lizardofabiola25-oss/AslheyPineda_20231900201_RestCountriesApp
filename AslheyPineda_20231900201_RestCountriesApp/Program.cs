using System;
using System.Net.Http;
using System.Text.Json;
using System.Threading.Tasks;

namespace AslheyPineda_20231900201_RestCountriesApp
{
    public class Country
    {
        public Name name { get; set; }
        public string region { get; set; }
        public long population { get; set; }
    }

    public class Name
    {
        public string common { get; set; }
    }

    class Program
    {
        static async Task Main(string[] args)
        {
            Console.WriteLine("Buscando países...");

            await FetchCountries();
        }

        static async Task FetchCountries()
        {
            using (HttpClient client = new HttpClient())
            {
                try
                {
                    string url = "https://restcountries.com/v3.1/all";
                    var response = await client.GetStringAsync(url);

                    var countries = JsonSerializer.Deserialize<Country[]>(response);

                    Console.WriteLine("Lista de países:");

                    foreach (var country in countries)
                    {
                        Console.WriteLine($"{country.name.common} | Región: {country.region} | Población: {country.population}");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error: " + ex.Message);
                }
            }
        }
    }
}