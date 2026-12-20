using SuLiFa.Enums;
using System.Security.Cryptography;
using System.Text;
namespace SuLiFa.Services
{
    public class GameService
    {
        public GameResult Decide(int user , int computer , List<string> moves)
        {
            Console.WriteLine(user);
            Console.WriteLine(computer);
            int d = (computer - user + moves.Count) % moves.Count;
            if (d == 0) return GameResult.Draw;
            return d <= moves.Count / 2 ? GameResult.Win : GameResult.Loss;
        }


        public (string key, string hmac) CalculateHash(string computerMove)
        {
            byte[] key = RandomNumberGenerator.GetBytes(32);
            byte[] mac = HMACSHA256.HashData(key ,Encoding.UTF8.GetBytes(computerMove));
            return (Convert.ToHexString(key), Convert.ToHexString(mac));
        }


        public int GenerateMove(List<string> moves)
        {
            int rand = Random.Shared.Next(0, moves.Count);
            return rand;
        }
    }
}
