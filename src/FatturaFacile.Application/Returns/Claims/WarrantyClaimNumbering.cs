// <copyright file="WarrantyClaimNumbering.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Numbers the warranty claims "CLM-yyyy-0001" per company and year (Laravel "ReturnsNumbering").
/// </summary>
/// <param name="claims">The warranty claims.</param>
public sealed class WarrantyClaimNumbering(IRepository<WarrantyClaim> claims)
{
    /// <summary>The prefix of the number.</summary>
    public const string Prefix = "CLM";

    /// <summary>
    /// Gets the next number of a year.
    /// </summary>
    /// <param name="year">The year.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The number.</returns>
    public Task<string> NextAsync(int year, CancellationToken cancellationToken) => NextCoreAsync(year, cancellationToken);

    private async Task<string> NextCoreAsync(int year, CancellationToken cancellationToken)
    {
        var stem = Prefix + "-" + year.ToString(CultureInfo.InvariantCulture) + "-";
        var used = await claims.ListAsync(c => c.ClaimNumber.StartsWith(stem), cancellationToken).ConfigureAwait(false);
        return ReturnsNumbering.Following(stem, used.Select(c => c.ClaimNumber));
    }
}
