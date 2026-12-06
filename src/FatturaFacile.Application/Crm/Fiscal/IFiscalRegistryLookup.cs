// <copyright file="IFiscalRegistryLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Crm.Fiscal;

/// <summary>
/// Checks a fiscal identifier against a registry (Laravel "FiscalLookupService"). The default implementation only
/// checks the format and the check digit; a host can register a registry-backed implementation (VIES, Zefix, ...).
/// </summary>
public interface IFiscalRegistryLookup
{
    /// <summary>
    /// Looks an identifier up.
    /// </summary>
    /// <param name="country">The country code ("IT" or "CH").</param>
    /// <param name="identifierType">The kind of identifier: "vat" or "uid".</param>
    /// <param name="identifier">The identifier, in any notation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lookup outcome.</returns>
    public Task<FiscalLookupResult> LookupAsync(string country, string identifierType, string identifier, CancellationToken cancellationToken);
}
