// <copyright file="AccessEventTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Siem;

/// <summary>The events of the access audit log.</summary>
public static class AccessEventTypes
{
    /// <summary>The "LoginSuccess" value.</summary>
    public const string LoginSuccess = "LoginSuccess";

    /// <summary>The "LoginFailed" value.</summary>
    public const string LoginFailed = "LoginFailed";

    /// <summary>The "MfaChallengeFailed" value.</summary>
    public const string MfaChallengeFailed = "MfaChallengeFailed";

    /// <summary>The "TokenRefreshed" value.</summary>
    public const string TokenRefreshed = "TokenRefreshed";

    /// <summary>The "Logout" value.</summary>
    public const string Logout = "Logout";

    /// <summary>The "SessionRevoked" value.</summary>
    public const string SessionRevoked = "SessionRevoked";

    /// <summary>The "ImpossibleTravelAlert" value.</summary>
    public const string ImpossibleTravelAlert = "ImpossibleTravelAlert";

    /// <summary>The longest value.</summary>
    public const int MaxLength = 40;

    /// <summary>Gets every value.</summary>
    public static IReadOnlyList<string> All { get; } = [LoginSuccess, LoginFailed, MfaChallengeFailed, TokenRefreshed, Logout, SessionRevoked, ImpossibleTravelAlert];
}
