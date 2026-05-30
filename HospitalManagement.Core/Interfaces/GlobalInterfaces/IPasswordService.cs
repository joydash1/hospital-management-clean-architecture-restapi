using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.GlobalInterfaces
{
    public interface IPasswordService
    {
        (string hash, string salt) HashPassword(string password);
        bool VerifyPassword(string password, string storedHash, string storedSalt);
    }
}
