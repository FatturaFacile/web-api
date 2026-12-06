// <copyright file="FormatFiscalRegistryLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Default <see cref="IFiscalRegistryLookup"/>: no external registry is queried, the identifier is only normalized
/// and checked for format and check digit. A well-formed identifier is reported as verified with the source
/// "format_check".
/// </summary>
public sealed class FormatFiscalRegistryLookup : IFiscalRegistryLookup
{
    /// <summary>
    /// The source reported by this lookup.
    /// </summary>
    public const string SourceName = "format_check";

    /// <inheritdoc/>
    public Task<FiscalLookupResult> LookupAsync(string country, string identifierType, string identifier, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(country);
        ArgumentNullException.ThrowIfNull(identifierType);
        var normalized = Contact.NormalizeIdentifier(identifier);
        var valid = FiscalIdentifiers.IsValid(country, normalized);
        return Task.FromResult(new FiscalLookupResult(country, identifierType, normalized, valid, valid, SourceName));
    }
}
