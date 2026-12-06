// <copyright file="ReceivablesCustomers.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// Looks a customer up for the customer scoped endpoints.
/// </summary>
public static class ReceivablesCustomers
{
    /// <summary>
    /// Loads a customer of the tenant.
    /// </summary>
    /// <param name="contacts">The contact repository (tenant scoped).</param>
    /// <param name="customerId">The identifier to look up.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The contact found.</returns>
    /// <exception cref="EntityNotFoundException">The customer does not exist in the tenant.</exception>
    public static Task<Contact> RequireAsync(IRepository<Contact> contacts, Guid customerId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(contacts);
        return RequireCoreAsync(contacts, customerId, cancellationToken);
    }

    private static async Task<Contact> RequireCoreAsync(IRepository<Contact> contacts, Guid customerId, CancellationToken cancellationToken)
    {
        var customer = await contacts.GetByIdAsync(customerId, cancellationToken).ConfigureAwait(false);
        return customer ?? throw EntityNotFoundException.For(nameof(Contact), customerId);
    }
}
