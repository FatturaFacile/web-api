// <copyright file="ArubaConnectionResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ArubaEInvoicing;

/// <summary>The outcome of a sign-in to Aruba.</summary>
/// <param name="Ok">Whether Aruba accepted the credentials.</param>
/// <param name="Error">Why Aruba refused them.</param>
/// <param name="AccessToken">The access token.</param>
/// <param name="AccessTokenExpiresAt">When the access token expires.</param>
/// <param name="RefreshToken">The refresh token.</param>
/// <param name="RefreshTokenExpiresAt">When the refresh token expires.</param>
/// <param name="UserInfo">What Aruba knows about the user.</param>
/// <param name="UsedSpaceKb">The space used, in kilobytes.</param>
/// <param name="MaxSpaceKb">The space available, in kilobytes.</param>
public sealed record ArubaConnectionResult(
    bool Ok,
    string? Error,
    string? AccessToken,
    DateTime? AccessTokenExpiresAt,
    string? RefreshToken,
    DateTime? RefreshTokenExpiresAt,
    IReadOnlyDictionary<string, string?> UserInfo,
    int? UsedSpaceKb,
    int? MaxSpaceKb)
{
    /// <summary>Builds the outcome of a refused sign-in.</summary>
    /// <param name="error">Why Aruba refused the credentials.</param>
    /// <returns>The outcome.</returns>
    public static ArubaConnectionResult Refused(string error) =>
        new(Ok: false, error, AccessToken: null, AccessTokenExpiresAt: null, RefreshToken: null, RefreshTokenExpiresAt: null, new Dictionary<string, string?>(StringComparer.Ordinal), UsedSpaceKb: null, MaxSpaceKb: null);
}
