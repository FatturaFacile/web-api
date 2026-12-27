// <copyright file="FatturaFacileClaimTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Infrastructure.Identity;

/// <summary>
/// The custom claims issued in the authentication cookie and in the bearer tokens.
/// </summary>
public static class FatturaFacileClaimTypes
{
    /// <summary>
    /// "true" when the user is a platform administrator.
    /// </summary>
    public const string IsPlatformAdmin = "ff:is_platform_admin";

    /// <summary>
    /// "true" when the account is active.
    /// </summary>
    public const string IsActive = "ff:is_active";

    /// <summary>
    /// The preferred locale of the user.
    /// </summary>
    public const string Locale = "ff:locale";

    /// <summary>
    /// The display name of the user.
    /// </summary>
    public const string DisplayName = "ff:name";

    /// <summary>
    /// The claim that carries the identifier of the server-side session of the identity.
    /// </summary>
    public const string SessionId = "ff:sid";

    /// <summary>
    /// The owner impersonating the account of the identity.
    /// </summary>
    public const string Impersonator = "ff:imp";

    /// <summary>
    /// The only company an impersonation works in.
    /// </summary>
    public const string ImpersonationTenant = "ff:imp_tenant";

    /// <summary>
    /// The end of an impersonation, in UTC ticks.
    /// </summary>
    public const string ImpersonationExpiry = "ff:imp_exp";
}
