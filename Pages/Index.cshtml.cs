using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using SuLiFa.Attributes;
namespace SuLiFa.Pages
{
    public class IndexModel : PageModel
    {
        [BindProperty]
        [MinLength(3, ErrorMessage ="The number of moves should be more or equal to 3")]
        [OddCountList]
        [NoEmptyMoves]
        [UniqueMoves]
        public List<string> Moves { get; set; } = new();
        public void OnGet()
        {
            var json = HttpContext.Session.GetString("moves");

            Moves = json == null
                ? new List<string> { "Rook", "Scissors", "Paper" }
                : JsonSerializer.Deserialize<List<string>>(json);

        }

        public IActionResult OnPost()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            var json = JsonSerializer.Serialize(Moves);
            HttpContext.Session.SetString("moves", json);
            foreach(var s in Moves)
            {
                Console.WriteLine(s);
            }
            Console.WriteLine("It has posted");
            return RedirectToPage();
        }
    }
}
