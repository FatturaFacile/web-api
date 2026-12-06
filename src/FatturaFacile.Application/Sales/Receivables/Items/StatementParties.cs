// <copyright file="StatementParties.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Loads the tenant and the customer printed on a statement.
/// </summary>
/// <param name="contacts">The contact repository.</param>
/// <param name="tenants">The tenant repository.</param>
/// <param name="tenantProvider">The current tenant.</param>
public sealed class StatementParties(IRepository<Contact> contacts, IRepository<Tenant> tenants, ITenantProvider tenantProvider)
{
    /// <summary>
    /// Loads the parties; the customer must exist in the tenant.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The parties.</returns>
    public async Task<StatementParty> LoadAsync(Guid customerId, CancellationToken cancellationToken)
    {
        var customer = await ReceivablesCustomers.RequireAsync(contacts, customerId, cancellationToken).ConfigureAwait(false);
        var tenant = tenantProvider.TenantId is { } id ? await tenants.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) : null;
        return new StatementParty(
            new StatementTenantDto(tenant?.Id, tenant?.LegalName ?? string.Empty),
            new StatementCustomerDto(customer.Id, customer.DisplayName, customer.Email));
    }
}
