using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.Text.Json;
namespace SuLiFa.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        public List<string> Moves { get; set; } = new();
        public void OnGet()
        {
            var json = HttpContext.Session.GetString("moves");

            Moves = json == null
                ? new List<string> { "Rook", "Scissors", "Paper" }
                : JsonSerializer.Deserialize<List<string>>(json);

        }

        public void OnPost()
        {
            var json = JsonSerializer.Serialize(Moves);
            HttpContext.Session.SetString("moves", json);
            foreach(var s in Moves)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("It has posted");
        }
    }
}
