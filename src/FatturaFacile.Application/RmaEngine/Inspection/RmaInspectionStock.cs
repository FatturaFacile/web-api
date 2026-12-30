// <copyright file="RmaInspectionStock.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// Books the stock effect of the inspection of a line. Sellable goods return to the warehouse; quarantine goods enter the quarantine bin of
/// the warehouse (and block their lot) and written-off goods enter and leave the scrap bin, so the write-off stays on the movement trail;
/// goods for the supplier enter the warehouse and a supplier return is drafted for them.
/// </summary>
/// <param name="booker">The stock booker.</param>
/// <param name="supplierReturns">The supplier return writer.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="lots">The stock lots.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work; the calling command is transactional.</param>
public sealed class RmaInspectionStock(
    RmaStockBooker booker,
    SupplierReturnWriter supplierReturns,
    IRepository<Supplier> suppliers,
    IRepository<StockLot> lots,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>The type of document the movements are booked for.</summary>
    public const string OriginType = "rma_engine";

    /// <summary>The zone type of the quarantine bins.</summary>
    public const string QuarantineZone = "quarantine";

    /// <summary>The zone type of the scrap bins.</summary>
    public const string ScrapZone = "scrap_expired";

    /// <summary>
    /// Books the goods of a line.
    /// </summary>
    /// <param name="rma">The return.</param>
    /// <param name="line">The line.</param>
    /// <param name="disposition">The disposition.</param>
    /// <param name="supplierId">The supplier of the goods, when it was given.</param>
    /// <param name="requestedWarehouse">The requested warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The outcome of the booking.</returns>
    public Task<RmaStockOutcome> BookAsync(RmaAuthorization rma, RmaAuthorizationLine line, string disposition, Guid? supplierId, Guid? requestedWarehouse, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rma);
        ArgumentNullException.ThrowIfNull(line);
        ArgumentNullException.ThrowIfNull(disposition);
        return BookCoreAsync(rma, line, disposition, supplierId, requestedWarehouse, cancellationToken);
    }

    private static string Note(string kind, RmaAuthorization rma) => "Return " + rma.RmaNumber + " (" + kind + ")";

    private async Task<RmaStockOutcome> BookCoreAsync(RmaAuthorization rma, RmaAuthorizationLine line, string disposition, Guid? supplierId, Guid? requestedWarehouse, CancellationToken cancellationToken)
    {
        var warehouse = await booker.WarehouseAsync(requestedWarehouse ?? rma.WarehouseId, cancellationToken).ConfigureAwait(false);
        var origin = new RmaStockOrigin(OriginType, rma.Id);
        var quantity = line.ReceivedQty;
        switch (disposition)
        {
            case RmaEngineDispositions.QuarantineRepair:
                var quarantined = await booker.ReceiveForAsync(line.ProductId, quantity, warehouse, origin, Note("quarantine", rma), QuarantineZone, cancellationToken).ConfigureAwait(false);
                await BlockLotAsync(rma, line, cancellationToken).ConfigureAwait(false);
                await SaveAsync(cancellationToken).ConfigureAwait(false);
                return new RmaStockOutcome(quarantined, warehouse, SupplierReturnId: null, SupplierReturnNumber: null, SupplierId: null);
            case RmaEngineDispositions.ScrapWriteOff:
                _ = await booker.ReceiveForAsync(line.ProductId, quantity, warehouse, origin, Note("scrap in", rma), ScrapZone, cancellationToken).ConfigureAwait(false);
                await SaveAsync(cancellationToken).ConfigureAwait(false);
                var scrapped = await booker.IssueFromAsync(line.ProductId, quantity, warehouse, origin, Note("scrap out", rma), ScrapZone, cancellationToken).ConfigureAwait(false);
                await SaveAsync(cancellationToken).ConfigureAwait(false);
                return new RmaStockOutcome(scrapped, warehouse, SupplierReturnId: null, SupplierReturnNumber: null, SupplierId: null);
            case RmaEngineDispositions.ReturnToSupplier:
                return await ReturnToSupplierAsync(rma, line, supplierId, warehouse, cancellationToken).ConfigureAwait(false);
            default:
                var restocked = await booker.ReceiveForAsync(line.ProductId, quantity, warehouse, origin, Note("restock", rma), zone: null, cancellationToken).ConfigureAwait(false);
                await SaveAsync(cancellationToken).ConfigureAwait(false);
                return new RmaStockOutcome(restocked, warehouse, SupplierReturnId: null, SupplierReturnNumber: null, SupplierId: null);
        }
    }

    private async Task<RmaStockOutcome> ReturnToSupplierAsync(RmaAuthorization rma, RmaAuthorizationLine line, Guid? supplierId, Guid warehouse, CancellationToken cancellationToken)
    {
        var chosen = supplierId ?? line.SupplierId;
        if (chosen is not { } id || !await suppliers.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw RmaEngineErrors.SupplierMissing(line.Description);
        }

        var origin = new RmaStockOrigin(OriginType, rma.Id);
        var movement = await booker.ReceiveForAsync(line.ProductId, line.ReceivedQty, warehouse, origin, Note("supplier", rma), zone: null, cancellationToken).ConfigureAwait(false);
        var draft = new SupplierReturnDraft(
            id,
            warehouse,
            rma.Id,
            ReasonCode: null,
            Carrier: null,
            TrackingNumber: null,
            rma.Currency,
            CreditExpected: null,
            rma.RmaNumber,
            [new SupplierReturnDraftLine(line.ProductId, line.Description, line.ReceivedQty, UnitCost: null, GoodsReceiptItemId: null, line.Id, line.SerialNumber, line.LotNumber)]);
        var created = await supplierReturns.CreateAsync(draft, cancellationToken).ConfigureAwait(false);
        await SaveAsync(cancellationToken).ConfigureAwait(false);
        return new RmaStockOutcome(movement, warehouse, created.Id, created.ReturnNumber, id);
    }

    /// <summary>The stock reads go to the database: what one booking wrote has to be there before the next one.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the booking is saved.</returns>
    private async Task SaveAsync(CancellationToken cancellationToken) =>
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

    private async Task BlockLotAsync(RmaAuthorization rma, RmaAuthorizationLine line, CancellationToken cancellationToken)
    {
        if (line.LotOrSerialId is not { } lotId)
        {
            return;
        }

        var lot = await lots.GetByIdAsync(lotId, cancellationToken).ConfigureAwait(false);
        if (lot is not { IsQuarantined: false })
        {
            return;
        }

        lot.MoveToQuarantine(locationId: null, "Return " + rma.RmaNumber, clock.UtcNow);
        lots.Update(lot);
    }
}
