// <copyright file="NonconformityReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FluentValidation.Results;

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>Checks the records a non-conformity form refers to: they must belong to the active company.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="lots">The lots.</param>
/// <param name="purchaseOrders">The purchaseOrders.</param>
/// <param name="salesOrders">The salesOrders.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="tenants">The active company.</param>
public sealed class NonconformityReferences(
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<StockLot> lots,
    IRepository<PurchaseOrder> purchaseOrders,
    IRepository<SalesOrder> salesOrders,
    IRepository<TenantMembership> memberships,
    ITenantProvider tenants)
{
    /// <summary>Checks the references of the form.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="body">The form.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckAsync(ICollection<ValidationFailure> failures, NonconformityFields body, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(body);
        return CheckCoreAsync(failures, body, cancellationToken);
    }

    /// <summary>Checks that the owner, when sent, is a member of the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="ownerId">The owner.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckOwnerAsync(ICollection<ValidationFailure> failures, Guid? ownerId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckMemberCoreAsync(failures, "owner_id", ownerId, cancellationToken);
    }

    /// <summary>Checks that a user belongs to the company.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field of the user.</param>
    /// <param name="userId">The user.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckMemberAsync(ICollection<ValidationFailure> failures, string field, Guid? userId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckMemberCoreAsync(failures, field, userId, cancellationToken);
    }

    /// <summary>Checks that the contact exists.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="contactId">The contact.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task CheckContactAsync(ICollection<ValidationFailure> failures, Guid? contactId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(failures);
        return CheckContactCoreAsync(failures, contactId, cancellationToken);
    }

    private static void Invalid(ICollection<ValidationFailure> failures, string field) =>
        ContractRules.Add(failures, field, $"The selected {ContractRules.Label(field)} is invalid.");

    private async Task CheckMemberCoreAsync(ICollection<ValidationFailure> failures, string field, Guid? ownerId, CancellationToken cancellationToken)
    {
        if (ownerId is { } user
            && !(tenants.TenantId is { } tenant && await memberships.AnyAsync(m => m.TenantId == tenant && m.UserId == user, cancellationToken).ConfigureAwait(false)))
        {
            Invalid(failures, field);
        }
    }

    private async Task CheckContactCoreAsync(ICollection<ValidationFailure> failures, Guid? contactId, CancellationToken cancellationToken)
    {
        if (contactId is { } id && !await contacts.AnyAsync(x => x.Id == id, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "contact_id");
        }
    }

    private async Task CheckCoreAsync(ICollection<ValidationFailure> failures, NonconformityFields body, CancellationToken cancellationToken)
    {
        await CheckMemberCoreAsync(failures, "owner_id", body.OwnerId.Value, cancellationToken).ConfigureAwait(false);

        await CheckContactCoreAsync(failures, body.ContactId.Value, cancellationToken).ConfigureAwait(false);

        if (body.ProductId.Value is { } productId && !await products.AnyAsync(x => x.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "product_id");
        }

        if (body.StockLotId.Value is { } stockLotId && !await lots.AnyAsync(x => x.Id == stockLotId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "stock_lot_id");
        }

        if (body.PurchaseOrderId.Value is { } purchaseOrderId && !await purchaseOrders.AnyAsync(x => x.Id == purchaseOrderId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "purchase_order_id");
        }

        if (body.SalesOrderId.Value is { } salesOrderId && !await salesOrders.AnyAsync(x => x.Id == salesOrderId, cancellationToken).ConfigureAwait(false))
        {
            Invalid(failures, "sales_order_id");
        }

        // The production orders and inspection plans of manufacturing are not ported: no id can be checked, so none is accepted.
        if (body.ProductionOrderId.Value is not null)
        {
            Invalid(failures, "production_order_id");
        }

        if (body.InspectionPlanId.Value is not null)
        {
            Invalid(failures, "inspection_plan_id");
        }
    }
}
