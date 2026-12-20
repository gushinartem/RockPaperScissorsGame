using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using SuLiFa.Attributes;
using SuLiFa.Enums;
using SuLiFa.Services;
using System.Security.Cryptography;
using System.Text;
namespace SuLiFa.Pages
{
    public class IndexModel : PageModel
    {
        private GameSessionService _gameSession { get; set; }
        private GameService _game { get; set; }


        public IndexModel(GameService game, GameSessionService gameSession)
        {
            _game = game;
            _gameSession = gameSession;
        }


        [BindProperty]
        [MinLength(3, ErrorMessage ="The number of moves should be more or equal to 3")]
        [OddCountList]
        [NoEmptyMoves]
        [UniqueMoves]
        public List<string> Moves { get; set; } = new();


        public string? Hmac { get; set; }
        public string? Key { get; set; }
        public int ComputerMoveId { get; set; }
        public GameResult? Result { get; set; } = null;


        public void OnGet()
        {
            LoadMoves();
            CalculateHmac();
        }

        public IActionResult OnPostSettings()
        {
            if (!ModelState.IsValid)
            {
                return RedirectToPage();
            }

            CalculateHmac();
            var json = JsonSerializer.Serialize(Moves);
            HttpContext.Session.SetString("moves", json);
            return RedirectToPage();
        }

        public IActionResult OnPostPlay(int userMoveId)
        {
            LoadMoves();
            if (userMoveId < 0 || userMoveId >= Moves.Count) { return Page(); }
            if (!GetComputerHash()) return RedirectToPage();
            Result = _game.Decide(userMoveId, ComputerMoveId , Moves);
            CleanUp();
            return Page();
        }





        private void LoadMoves()
        {
            Moves = _gameSession.MovesFromSession();
        }

        private void CalculateHmac()
        {
            int compMoveId = _game.GenerateMove(Moves);
            (string key, string mac) = _game.CalculateHash(Moves[compMoveId]);
            Hmac = mac;
            _gameSession.LoadComputerHash(compMoveId, key, mac);
        }
        private bool GetComputerHash()
        {
            (Key, Hmac, ComputerMoveId) = _gameSession.GetComputerHash();
            if (ComputerMoveId == -1) return false;
            return true;
            
        }
        private void CleanUp()
        {
            _gameSession.CleanUpSession();
        }
    }
}
