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
        public enum GameResult 
        { 
            Win,
            Loss,
            Draw,

        }



        [BindProperty]
        [MinLength(3, ErrorMessage ="The number of moves should be more or equal to 3")]
        [OddCountList]
        [NoEmptyMoves]
        [UniqueMoves]
        public List<string> Moves { get; set; } = new();
        public int randomNum { get; set; }

        public GameResult? Result { get; set; } = null;
        public void OnGet()
        {
            LoadMoves();
            int dice = Random.Shared.Next(1, 7);
            randomNum = dice;
        }

        public IActionResult OnPostSettings()
        {
            if (!ModelState.IsValid)
            {
                return Page();
            }
            int dice = Random.Shared.Next(1, 7);
            randomNum = dice;
            var json = JsonSerializer.Serialize(Moves);
            HttpContext.Session.SetString("moves", json);
            return RedirectToPage();
        }

        public IActionResult OnPostPlay(int userMoveId, int randomN)
        {
            randomNum = randomN;
            LoadMoves();
            if(userMoveId < 0 || userMoveId >= Moves.Count)
            {
                return RedirectToPage();
            }
            if(userMoveId == 0)
            {
                Result = GameResult.Draw;
            }
            if(userMoveId == 1)
            {
                Result = GameResult.Win;
            }
            if(userMoveId == 2)
            {
                Result = GameResult.Loss;
            }
            return Page();
        }
        private void LoadMoves()
        {
            var json = HttpContext.Session.GetString("moves");
            Moves = json == null
                ? new List<string> { "Rook", "Scissors", "Paper" }
                : JsonSerializer.Deserialize<List<string>>(json);
        }
    }
}
