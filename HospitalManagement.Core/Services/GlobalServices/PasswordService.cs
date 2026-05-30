using HospitalManagement.Core.Interfaces.GlobalInterfaces;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace HospitalManagement.Core.Services.GlobalServices
{
    public class PasswordService : IPasswordService
    {
        public (string hash, string salt) HashPassword(string password)
        {
            var saltBytes = RandomNumberGenerator.GetBytes(64);
            var salt = Convert.ToBase64String(saltBytes);

            var hash = Convert.ToBase64String(
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: saltBytes,
                    prf: KeyDerivationPrf.HMACSHA512,
                    iterationCount: 100_000,
                    numBytesRequested: 64
                )
            );

            return (hash, salt);
        }

        public bool VerifyPassword(string password, string storedHash, string storedSalt)
        {
            var saltBytes = Convert.FromBase64String(storedSalt);

            var hash = Convert.ToBase64String(
                KeyDerivation.Pbkdf2(
                    password: password,
                    salt: saltBytes,
                    prf: KeyDerivationPrf.HMACSHA512,
                    iterationCount: 100_000,
                    numBytesRequested: 64
                )
            );

            return hash == storedHash;
        }
    }
}
