// <copyright file="CreditCustomerLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Sales.Receivables.Credit;

/// <summary>
/// Checks that a customer exists in the tenant (Laravel "ReceivablesController::ensureCustomer").
/// </summary>
/// <param name="contacts">The contact repository, scoped to the tenant.</param>
public sealed class CreditCustomerLookup(IRepository<Contact> contacts)
{
    /// <summary>
    /// Fails with a not found error when the customer does not exist in the tenant.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the customer exists.</returns>
    /// <exception cref="EntityNotFoundException">The customer does not exist in the tenant.</exception>
    public async Task EnsureAsync(Guid customerId, CancellationToken cancellationToken)
    {
        if (!await contacts.AnyAsync(contact => contact.Id == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), customerId);
        }
    }
}
