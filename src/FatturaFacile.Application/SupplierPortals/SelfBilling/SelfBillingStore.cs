// <copyright file="SelfBillingStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SupplierPortals;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>The repositories of the self-billing.</summary>
/// <param name="Agreements">The agreements.</param>
/// <param name="Runs">The runs.</param>
/// <param name="Lines">The run lines.</param>
/// <param name="Links">The claimed sources.</param>
/// <param name="Events">The histories.</param>
/// <param name="Suppliers">The suppliers.</param>
/// <param name="Contacts">The contacts of the suppliers.</param>
/// <param name="Addresses">The addresses of the contacts.</param>
/// <param name="Tenants">The companies.</param>
public sealed record SelfBillingStore(
    IRepository<SelfBillingAgreement> Agreements,
    IRepository<SelfBillingRun> Runs,
    IRepository<SelfBillingRunLine> Lines,
    IRepository<SelfBillingSourceLink> Links,
    IRepository<SelfBillingEvent> Events,
    IRepository<Supplier> Suppliers,
    IRepository<Contact> Contacts,
    IRepository<ContactAddress> Addresses,
    IRepository<Tenant> Tenants)
{
    /// <summary>An agreement of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The agreement.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The record does not exist.</exception>
    public async Task<SelfBillingAgreement> RequireAgreementAsync(Guid id, CancellationToken cancellationToken) =>
        await Agreements.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("self_billing_agreement");

    /// <summary>A run of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The run.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The record does not exist.</exception>
    public async Task<SelfBillingRun> RequireRunAsync(Guid id, CancellationToken cancellationToken) =>
        await Runs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw SupplierPortalErrors.Missing("self_billing_run");
}
