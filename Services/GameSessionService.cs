using Microsoft.AspNetCore.DataProtection.KeyManagement;
using System.Security.Cryptography;
using System.Text.Json;

namespace SuLiFa.Services
{
    public class GameSessionService
    {

        private readonly ISession _session;


        public GameSessionService(IHttpContextAccessor accessor)
        {
            _session = accessor.HttpContext.Session;
        }


        public List<string> MovesFromSession()
        {
            var json = _session.GetString("moves");
            return json == null
                ? new List<string> { "Rock", "Scissors", "Paper" }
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
            var key = _session.GetString("key");
            var mac = _session.GetString("mac");
            var id = _session.GetString("compMoveId");

            if (key is null || mac is null || id is null) return ("" ,"" , -1);
            return (
                JsonSerializer.Deserialize<string>(key)!,
                JsonSerializer.Deserialize<string>(mac)!,
                JsonSerializer.Deserialize<int>(id)
            );
        }



        public void CleanUpSession()
        {
            _session.Remove("key");
            _session.Remove("mac");
            _session.Remove("compMoveId");
        }
    }
}
