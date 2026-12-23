// <copyright file="IntrastatCompany.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Intrastat;

/// <summary>Reads the data of the active company that the lists carry.</summary>
/// <param name="companies">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class IntrastatCompany(IRepository<Tenant> companies, ITenantProvider tenantProvider)
{
    /// <summary>Gets the Italian VAT number of the company as the 11 digits the lists carry.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The digits, or <see langword="null"/> when the company has no Italian VAT number.</returns>
    public async Task<string?> VatNumberAsync(CancellationToken cancellationToken)
    {
        if (tenantProvider.TenantId is not { } id)
        {
            return null;
        }

        var company = await companies.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        var cleaned = string.Concat((company?.VatNumber ?? string.Empty).Where(c => !char.IsWhiteSpace(c) && c is not '.' and not '-'));
        var digits = cleaned.StartsWith("IT", StringComparison.OrdinalIgnoreCase) ? cleaned[2..] : cleaned;
        return IntrastatPatterns.ItalianVatNumber.IsMatch(digits) ? digits : null;
    }
}
