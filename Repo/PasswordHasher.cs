using BCryptNet = BCrypt.Net.BCrypt;

namespace LocalBazar.Utilities
{
    public class PasswordHasher : IPasswordHasher
    {
        public (string Hash, string Salt) HashPassword(string plain)
        {
            // BCrypt includes salt internally; we return empty Salt to keep model compatible
            var hash = BCryptNet.HashPassword(plain);
            return (hash, "");
        }

        public bool Verify(string plain, string hash)
        {
            return BCryptNet.Verify(plain, hash);
        }
    }
}