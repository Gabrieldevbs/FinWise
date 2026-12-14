using FinWise.Domain.Security.PasswordHashing;
using Konscious.Security.Cryptography;
using System.Runtime.InteropServices.Marshalling;
using System.Security.Cryptography;
using System.Text;

namespace FinWise.Infra.Security.PasswordHashing
{
    internal sealed class Argon2PasswordHasher : IPasswordHasher
    {
        const int DEGREE_OF_PARALLELISM = 1;
        const int ITERATIONS = 3;
        const int MEMORY_SIZE = 20 * 1024;
        const int SALT_SIZE = 16;
        const int HASH_SIZE = 32;

        public string HashPassword(string Password)
        {

            var Salt = RandomNumberGenerator.GetBytes(SALT_SIZE);

            var PasswordBytes = Encoding.UTF8.GetBytes(Password);

            var HashAlgorithm = new Argon2id(PasswordBytes)
            {
                DegreeOfParallelism = DEGREE_OF_PARALLELISM,
                Iterations = ITERATIONS,
                MemorySize = MEMORY_SIZE,
                Salt = Salt
            };

            var Hash = HashAlgorithm.GetBytes(HASH_SIZE);

            var CombinedBytes = new byte[Salt.Length + Hash.Length];

            Salt.CopyTo(CombinedBytes);
            Hash.CopyTo(CombinedBytes, index: Salt.Length);
            
            return Convert.ToBase64String(CombinedBytes);
        }

        public bool VerifyPassword(string Password, string PasswordHash)
        {
            var OldPasswordHash = Convert.FromBase64String(PasswordHash);
            var OldHash = new byte[HASH_SIZE];

            Array.Copy(OldPasswordHash, SALT_SIZE, OldHash, 0, HASH_SIZE);

            var NewPasswordHash = Convert.FromBase64String(HashPassword(Password));
            var NewHash = new byte[HASH_SIZE];

            return CryptographicOperations.FixedTimeEquals(OldHash, NewHash);
        }
    }
}
