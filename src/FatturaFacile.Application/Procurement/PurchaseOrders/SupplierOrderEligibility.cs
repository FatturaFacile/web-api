// <copyright file="SupplierOrderEligibility.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SupplierMaster;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Checks that a supplier can receive a purchase order (Laravel "ProcurementService::assertSupplierCanOrder"): the
/// supplier is active and unlocked, its qualification lets it order, no mandatory document expired and its contact exists.
/// </summary>
/// <param name="documents">The documents of the suppliers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="compliance">The supplier compliance gate.</param>
public sealed class SupplierOrderEligibility(IRepository<SupplierDocument> documents, IRepository<Contact> contacts, ITenantCalendar calendar, SupplierPurchaseGate compliance)
{
    /// <summary>
    /// Requires that the supplier can receive purchase orders.
    /// </summary>
    /// <param name="candidate">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the supplier is eligible.</returns>
    /// <exception cref="RequestValidationException">The supplier cannot receive orders (422 on the supplier).</exception>
    public Task RequireAsync(Supplier candidate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return RequireCoreAsync(candidate, cancellationToken);
    }

    /// <summary>
    /// Requires that a new purchase order may be raised: eligibility plus the certificate and rating policy.
    /// </summary>
    /// <param name="candidate">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the order may be raised.</returns>
    /// <exception cref="RequestValidationException">The supplier is refused (422 on the supplier).</exception>
    public Task RequireForNewOrderAsync(Supplier candidate, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(candidate);
        return RequireForNewOrderCoreAsync(candidate, cancellationToken);
    }

    private static RequestValidationException Refused(string message) => ProcurementErrors.RuleViolation("supplier_id", message);

    private static bool IsStopped(Supplier candidate) =>
        candidate.IsLocked
        || string.Equals(candidate.Status, SupplierStatuses.Suspended, StringComparison.Ordinal)
        || string.Equals(candidate.Status, SupplierStatuses.Blocked, StringComparison.Ordinal);

    private async Task RequireForNewOrderCoreAsync(Supplier candidate, CancellationToken cancellationToken)
    {
        await RequireCoreAsync(candidate, cancellationToken).ConfigureAwait(false);
        await compliance.EnsureAsync(candidate.Id, SupplierMasterRules.CreateStage, orderId: null, cancellationToken).ConfigureAwait(false);
    }

    private async Task RequireCoreAsync(Supplier candidate, CancellationToken cancellationToken)
    {
        if (IsStopped(candidate))
        {
            throw Refused($"The supplier is {candidate.Status}: no order can be issued.");
        }

        if (!SupplierQualificationStatuses.CanOrder(candidate.QualificationStatus))
        {
            throw Refused($"The supplier qualification is {candidate.QualificationStatus}: no order can be issued.");
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var expired = await documents.AnyAsync(
            d => d.SupplierId == candidate.Id && d.IsMandatory && d.ExpiresAt != null && d.ExpiresAt < today,
            cancellationToken).ConfigureAwait(false);
        if (expired)
        {
            throw Refused("A mandatory qualification document of the supplier is expired: no order can be issued.");
        }

        if (!await contacts.AnyAsync(c => c.Id == candidate.Id, cancellationToken).ConfigureAwait(false))
        {
            throw Refused("The supplier has no contact record with the same id: link it to a contact first.");
        }
    }
}
