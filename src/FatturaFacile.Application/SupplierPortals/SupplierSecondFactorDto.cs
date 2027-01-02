// <copyright file="SupplierSecondFactorDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>The sign-in is not finished: the second factor is asked.</summary>
/// <param name="SecondFactorToken">The token that names this sign-in.</param>
/// <param name="Method">"totp" or "email".</param>
/// <param name="ExpiresInSeconds">How long the sign-in stays open.</param>
public sealed record SupplierSecondFactorDto(string SecondFactorToken, string Method, int ExpiresInSeconds)
{
    /// <summary>Gets the outcome of the sign-in.</summary>
    public string Status { get; init; } = "SECOND_FACTOR_REQUIRED";

    /// <summary>Gets the purpose of the redeemed link.</summary>
    public string? Purpose { get; init; }

    /// <summary>Gets the record the redeemed link opens.</summary>
    public Guid? SubjectId { get; init; }
}
