using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.GlobalInterfaces
{
    public interface ICurrentUserService
    {
        int UserId { get; }
        string Email { get; }
        string Role { get; }
    }
}
