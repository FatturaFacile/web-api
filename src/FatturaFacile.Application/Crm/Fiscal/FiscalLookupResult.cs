// <copyright file="FiscalLookupResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// The outcome of a fiscal identifier lookup.
/// </summary>
/// <param name="Country">The country the identifier was checked for.</param>
/// <param name="IdentifierType">The kind of identifier: "vat" or "uid".</param>
/// <param name="Identifier">The normalized identifier.</param>
/// <param name="ValidFormat">Whether the format and the check digit are valid.</param>
/// <param name="Verified">Whether the identifier was confirmed by the lookup source.</param>
/// <param name="Source">The lookup source (for example "format_check").</param>
public sealed record FiscalLookupResult(
    string Country,
    string IdentifierType,
    string? Identifier,
    bool ValidFormat,
    bool Verified,
    string Source);
