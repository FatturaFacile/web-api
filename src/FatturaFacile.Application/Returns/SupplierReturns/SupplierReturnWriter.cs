// <copyright file="SupplierReturnWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.SupplierReturns;

/// <summary>
/// Stores a return to the supplier with its lines (Laravel "SupplierReturnService::create" and "draftFromRma"). The caller saves the
/// changes.
/// </summary>
/// <param name="returns">The supplier returns.</param>
/// <param name="returnLines">The lines of the supplier returns.</param>
/// <param name="reasons">The check of the reason codes.</param>
/// <param name="preparer">The check of the lines.</param>
/// <param name="numbering">The return numbers.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="events">The document events.</param>
public sealed class SupplierReturnWriter(
    IRepository<SupplierReturn> returns,
    IRepository<SupplierReturnLine> returnLines,
    RmaPreparer reasons,
    SupplierReturnLinePreparer preparer,
    SupplierReturnNumbering numbering,
    ITenantProvider tenants,
    IDocumentEventRecorder events)
{
    /// <summary>The name of the document type of the events of a return to the supplier.</summary>
    public const string EventType = "supplier_return";

    /// <summary>
    /// Requires that a supplier exists in the company.
    /// </summary>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the supplier is checked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The supplier does not exist.</exception>
    public Task EnsureSupplierAsync(Guid supplierId, CancellationToken cancellationToken) => preparer.EnsureSupplierAsync(supplierId, cancellationToken);

    /// <summary>
    /// Requires that a reason code exists and is active, when one is named.
    /// </summary>
    /// <param name="code">The reason code, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the code is checked.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The code is unknown or inactive.</exception>
    public Task EnsureReasonAsync(string? code, CancellationToken cancellationToken) =>
        string.IsNullOrEmpty(code) ? Task.CompletedTask : reasons.EnsureReasonAsync(code, cancellationToken);

    /// <summary>
    /// Checks and stores a return as a draft.
    /// </summary>
    /// <param name="draft">The return.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return, not yet saved.</returns>
    public Task<SupplierReturn> CreateAsync(SupplierReturnDraft draft, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(draft);
        return CreateCoreAsync(draft, cancellationToken);
    }

    /// <summary>
    /// Drafts the return to a supplier of the goods a return authorisation sent to that supplier (disposition
    /// "return_to_supplier"); the goods are already in the warehouse by then.
    /// </summary>
    /// <param name="rma">The return authorisation.</param>
    /// <param name="supplierId">The supplier.</param>
    /// <param name="warehouseId">The warehouse the goods are in.</param>
    /// <param name="lines">The inspected lines of the return authorisation that go to this supplier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The return, not yet saved.</returns>
    public Task<SupplierReturn> DraftFromRmaAsync(Rma rma, Guid supplierId, Guid? warehouseId, IReadOnlyList<RmaLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(lines);
        var draft = new SupplierReturnDraft(
            supplierId,
            warehouseId,
            rma.Id,
            rma.ReasonCode,
            Carrier: null,
            TrackingNumber: null,
            Currency: null,
            CreditExpected: null,
            rma.RmaNumber,
            [.. lines.Select(l => new SupplierReturnDraftLine(l.ProductId, l.Description, l.QuantityInspected, UnitCost: null, GoodsReceiptItemId: null, l.Id, l.SerialNumber, l.LotNumber))]);
        return CreateCoreAsync(draft, cancellationToken);
    }

    private async Task<SupplierReturn> CreateCoreAsync(SupplierReturnDraft draft, CancellationToken cancellationToken)
    {
        await preparer.EnsureSupplierAsync(draft.SupplierId, cancellationToken).ConfigureAwait(false);
        await EnsureReasonAsync(draft.ReasonCode, cancellationToken).ConfigureAwait(false);
        var lines = await preparer.PrepareAsync(draft.Lines, exceptReturnId: null, cancellationToken).ConfigureAwait(false);
        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var supplierReturn = new SupplierReturn(draft.SupplierId, number);
        supplierReturn.AssignTenant(tenants.TenantId);
        supplierReturn.Arrange(draft.SupplierId, draft.WarehouseId, draft.Currency ?? SupplierReturn.DefaultCurrency, draft.CreditExpected ?? SupplierReturnLinePreparer.Total(lines));
        supplierReturn.Describe(draft.RmaId, draft.ReasonCode, draft.Notes);
        supplierReturn.SetTransport(draft.Carrier, draft.TrackingNumber);
        await returns.AddAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
        foreach (var line in lines)
        {
            await returnLines.AddAsync(line.ToLine(supplierReturn.Id, tenants.TenantId), cancellationToken).ConfigureAwait(false);
        }

        await events.RecordAsync(
            EventType,
            supplierReturn.Id,
            "supplier_return_created",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["status"] = supplierReturn.Status },
            cancellationToken).ConfigureAwait(false);
        return supplierReturn;
    }
}
