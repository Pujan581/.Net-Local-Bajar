namespace LocalBazar.Utilities
{
    public interface IPasswordHasher
    {
        (string Hash, string Salt) HashPassword(string plain);
        bool Verify(string plain, string hash);
    }
}