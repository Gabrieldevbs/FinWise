using System;
using System.Collections.Generic;
using System.Text;

namespace FinWise.Domain.Security.PasswordHashing
{
    public interface IPasswordHasher
    {
        public string HashPassword(string Password);
        public bool VerifyPassword(string Password, string PasswordHash);
    }
}
