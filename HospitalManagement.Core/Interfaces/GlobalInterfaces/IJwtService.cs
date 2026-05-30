using HospitalManagement.Core.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace HospitalManagement.Core.Interfaces.GlobalInterfaces
{
    public interface IJwtService
    {
        /// <summary>Generates a signed JWT access token for the given user.</summary>
        string GenerateAccessToken(ApplicationUser user);

        /// <summary>Generates a cryptographically random refresh token string.</summary>
        string GenerateRefreshToken();

        /// <summary>
        /// Validates an access token (expired or not) and returns the embedded claims principal.
        /// Used during refresh-token rotation to read the userId from an expired JWT.
        /// </summary>
        System.Security.Claims.ClaimsPrincipal? GetPrincipalFromExpiredToken(string token);

        /// <summary>Returns how long (in minutes) an access token stays valid.</summary>
        int AccessTokenExpiryMinutes { get; }
        
    }
}
