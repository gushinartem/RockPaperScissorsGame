using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Security.Cryptography;
using System.Text.Json;

namespace SuLiFa.Services
{
    public class GameSessionService
    {

        public readonly ISession _session;


        public GameSessionService(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext.Session;
        }


        public List<string> MovesFromSession()
        {
            var json = _session.GetString("moves");
            return json == null
                ? new List<string> { "Rook", "Scissors", "Paper" }
                : JsonSerializer.Deserialize<List<string>>(json);
        }

        public void LoadComputerHash(int compMoveId , string key , string mac)
        {
            _session.SetString("compMoveId", JsonSerializer.Serialize(compMoveId));
            _session.SetString("key", JsonSerializer.Serialize(key));
            _session.SetString("mac", JsonSerializer.Serialize(mac));
        }

        public (string , string , int) GetComputerHash()
        {
            string key = JsonSerializer.Deserialize<string>(_session.GetString("key"));
            string hmac = JsonSerializer.Deserialize<string>(_session.GetString("mac")); ;
            int compMoveId = JsonSerializer.Deserialize<int>(_session.GetString("compMoveId"));
            return (key, hmac, compMoveId);
        }



        public void CleanUpSession()
        {
            _session.Remove("key");
            _session.Remove("mac");
            _session.Remove("compMoveId");
        }
    }
}
