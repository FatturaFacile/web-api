// <copyright file="SelfInvoiceTenants.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>Loads the company the self-invoices are issued for: its fiscal data goes in the file.</summary>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The active company.</param>
public sealed class SelfInvoiceTenants(IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>Loads the active company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">There is no active company.</exception>
    public async Task<Tenant> RequireAsync(CancellationToken cancellationToken)
    {
        var id = tenantProvider.TenantId ?? throw EsterometroErrors.MissingTenantFiscalData("tenant");
        return await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EsterometroErrors.MissingTenantFiscalData("tenant");
    }
}
