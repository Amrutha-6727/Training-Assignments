using System.Text;

namespace Bajaj.Corporate.Events.Application.Service;

public sealed class PasswordHashService
{
    private const int WorkFactor = 12;
    private const int MaximumBcryptPasswordBytes = 72;

    public string HashPassword(string password)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(password);
        EnsureSupportedLength(password);
        return BCrypt.Net.BCrypt.HashPassword(password, workFactor: WorkFactor);
    }

    public bool VerifyPassword(string password, string passwordHash)
    {
        if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(passwordHash) ||
            Encoding.UTF8.GetByteCount(password) > MaximumBcryptPasswordBytes)
        {
            return false;
        }

        return BCrypt.Net.BCrypt.Verify(password, passwordHash);
    }




    private static void EnsureSupportedLength(string password)
    {
        if (Encoding.UTF8.GetByteCount(password) > MaximumBcryptPasswordBytes)
        {
            throw new ArgumentException("BCrypt passwords cannot exceed 72 UTF-8 bytes.", nameof(password));
        }
    }
}
