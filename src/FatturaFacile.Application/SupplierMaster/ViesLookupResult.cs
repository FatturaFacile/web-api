// <copyright file="ViesLookupResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierMaster;

/// <summary>The result of a VIES lookup.</summary>
/// <param name="Status">invalid_format, unavailable, invalid or ok.</param>
/// <param name="FormalValid">Whether the number is well formed.</param>
/// <param name="Valid">Whether it is registered.</param>
/// <param name="Name">The registered name.</param>
/// <param name="Address">The registered address.</param>
/// <param name="CountryCode">The country.</param>
/// <param name="VatNumber">The number.</param>
/// <param name="CheckedAt">When it was checked.</param>
/// <param name="Source">The source.</param>
public sealed record ViesLookupResult(
    string Status,
    bool FormalValid,
    bool Valid,
    string? Name,
    string? Address,
    string CountryCode,
    string VatNumber,
    DateTime CheckedAt,
    string Source = "vies");
