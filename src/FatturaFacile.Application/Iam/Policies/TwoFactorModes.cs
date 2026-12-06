// <copyright file="TwoFactorModes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Iam.Policies;

/// <summary>
/// The values of "two_factor.require_for" and the second factor methods a tenant can allow.
/// </summary>
public static class TwoFactorModes
{
    /// <summary>
    /// No member is required to use a second factor.
    /// </summary>
    public const string None = "none";

    /// <summary>
    /// Every member is required to use a second factor.
    /// </summary>
    public const string All = "all";

    /// <summary>
    /// The members with the listed roles are required to use a second factor.
    /// </summary>
    public const string Roles = "roles";

    /// <summary>
    /// Gets the second factor methods a tenant can allow.
    /// </summary>
    public static IReadOnlyList<string> Methods { get; } = ["totp", "email", "sms", "webauthn", "push"];
}
