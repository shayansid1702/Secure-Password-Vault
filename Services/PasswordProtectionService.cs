
using Microsoft.AspNetCore.DataProtection;

namespace SecurePasswordVault.Services
{
    public class PasswordProtectionService
    {
        private readonly IDataProtector _protector;

        public PasswordProtectionService(
            IDataProtectionProvider provider)
        {
            _protector = provider.CreateProtector(
                "SecurePasswordVault.Passwords.v1");
        }

        public string Encrypt(string password)
        {
            return _protector.Protect(password);
        }

        public string Decrypt(string encryptedPassword)
        {
            return _protector.Unprotect(encryptedPassword);
        }
    }
}
