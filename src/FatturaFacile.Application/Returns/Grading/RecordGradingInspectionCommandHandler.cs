// <copyright file="RecordGradingInspectionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.Rmas;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Handles <see cref="RecordGradingInspectionCommand"/> (Laravel "ReturnGradingService::inspectAndGrade"): a grade A unit, or one
/// with the disposition "restock_primary", goes back to the primary stock; a grade B or C unit, or one with the disposition
/// "convert_b_stock", becomes a devalued B-stock item in the outlet warehouse; a unit with the disposition "return_to_supplier" enters
/// the warehouse and drafts a return to the supplier; scrapped units move no stock. The line and the status of the customer return
/// follow.
/// </summary>
/// <param name="settings">The returns settings.</param>
/// <param name="products">The products.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="inspections">The grading inspections.</param>
/// <param name="customerReturns">The customer returns.</param>
/// <param name="customerReturnLines">The lines of the customer returns.</param>
/// <param name="numbering">The inspection numbers.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="provisioner">The provisioner of B-stock items.</param>
/// <param name="supplierReturns">The writer of the returns to the supplier.</param>
/// <param name="assembler">The assembler of the views.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordGradingInspectionCommandHandler(
    ReturnsSettingsProvider settings,
    IRepository<CatalogProduct> products,
    IRepository<Supplier> suppliers,
    IRepository<Warehouse> warehouses,
    IRepository<ReturnGradingInspection> inspections,
    IRepository<CustomerReturn> customerReturns,
    IRepository<CustomerReturnLine> customerReturnLines,
    GradingNumbering numbering,
    RmaStockBooker booker,
    BStockProvisioner provisioner,
    SupplierReturnWriter supplierReturns,
    GradingAssembler assembler,
    ICurrentUserService currentUser,
    ITenantProvider tenants,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordGradingInspectionCommand, ReturnGradingInspectionDto>
{
    /// <summary>The type of document the stock movements of an inspection are booked for.</summary>
    public const string OriginType = "returns_grading_inspection";

    /// <summary>The name of the document type of the events of a grading inspection.</summary>
    public const string EventType = "return_grading_inspection";

    /// <summary>The code of the warehouse the B-stock goes to when no other is named.</summary>
    public const string OutletWarehouseCode = "OUTLET";

    private const string TargetField = "target_warehouse_id";

    private const string SupplierReturnReason = "defective";

    private static readonly string[] BeforeInspection = [CustomerReturnStatuses.Requested, CustomerReturnStatuses.Approved, CustomerReturnStatuses.Received];

    /// <inheritdoc/>
    public Task<ReturnGradingInspectionDto> Handle(RecordGradingInspectionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static decimal Round(decimal value, int digits) => Math.Round(value, digits, MidpointRounding.AwayFromZero);

    private async Task<ReturnGradingInspectionDto> HandleCoreAsync(RecordGradingInspectionCommand command, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(command.ProductId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.ProductUnknown();
        var grade = command.Grade.Value!;
        var disposition = command.Disposition.Value!;
        var quantity = Round(command.QuantityInspected.Value!.Value, 4);
        var setting = await settings.EnsureAsync(cancellationToken).ConfigureAwait(false);
        var originalCost = Round(command.OriginalUnitCost.Value ?? product.CostPrice, 4);
        var devaluation = grade switch
        {
            ReturnGrades.GradeB => Round(command.DevaluationPercent.Value ?? setting.OutletDevaluationGradeBPercent, 2),
            ReturnGrades.GradeC => Round(command.DevaluationPercent.Value ?? setting.OutletDevaluationGradeCPercent, 2),
            _ => 0m,
        };
        var revalued = Round(originalCost * (1m - (devaluation / 100m)), 4);
        var number = await numbering.NextAsync(cancellationToken).ConfigureAwait(false);
        var inspection = new ReturnGradingInspection(number, product.Id, quantity, grade, disposition, clock.UtcNow);
        inspection.AssignTenant(tenants.TenantId);

        var outcome = await RouteAsync(command, product, inspection, setting, (quantity, originalCost, devaluation, revalued), cancellationToken).ConfigureAwait(false);
        var photos = command.PhotoUrls.Value!.Select(u => u.Trim()).ToList();
        inspection.SetSources(command.CustomerReturnId.Value, command.CustomerReturnLineId.Value, command.RmaId.Value, command.RmaLineId.Value);
        inspection.SetEvidence(command.SerialNumber.Value, command.LotNumber.Value, GradingJson.Write(command.Checklist.Value, GradingJson.EmptyList), photos, command.InspectorNotes.Value, currentUser.UserId);
        inspection.SetCosts(originalCost, devaluation, revalued);
        inspection.SetOutcome(outcome.WarehouseId, command.SupplierId.Value, outcome.SupplierReturnId, outcome.Refurbished?.Id, outcome.MovementId);
        await inspections.AddAsync(inspection, cancellationToken).ConfigureAwait(false);

        await UpdateCustomerReturnAsync(command, inspection, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(
            EventType,
            inspection.Id,
            "grading_inspection_recorded",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["grade"] = grade, ["disposition"] = disposition, ["refurbished_item_id"] = outcome.Refurbished?.Id },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await assembler.BuildInspectionsAsync([inspection], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<GradingOutcome> RouteAsync(
        RecordGradingInspectionCommand command,
        CatalogProduct product,
        ReturnGradingInspection inspection,
        ReturnsSetting setting,
        (decimal Quantity, decimal OriginalCost, decimal Devaluation, decimal Revalued) figures,
        CancellationToken cancellationToken)
    {
        var grade = inspection.Grade;
        var disposition = inspection.Disposition;
        var origin = new RmaStockOrigin(OriginType, inspection.Id);
        if (string.Equals(grade, ReturnGrades.GradeA, StringComparison.Ordinal) || string.Equals(disposition, GradingDispositions.RestockPrimary, StringComparison.Ordinal))
        {
            var warehouseId = await booker.WarehouseAsync(command.TargetWarehouseId.Value, TargetField, cancellationToken).ConfigureAwait(false);
            var movement = await booker.ReceiveForAsync(product.Id, figures.Quantity, warehouseId, origin, "Grade A restock from return inspection " + inspection.InspectionNumber, zone: null, cancellationToken).ConfigureAwait(false);
            return new GradingOutcome(warehouseId, movement, Refurbished: null, SupplierReturnId: null);
        }

        if (string.Equals(grade, ReturnGrades.GradeB, StringComparison.Ordinal)
            || string.Equals(grade, ReturnGrades.GradeC, StringComparison.Ordinal)
            || string.Equals(disposition, GradingDispositions.ConvertBStock, StringComparison.Ordinal))
        {
            var warehouseId = await OutletWarehouseAsync(command.TargetWarehouseId.Value ?? setting.OutletWarehouseId, cancellationToken).ConfigureAwait(false);
            var item = await provisioner.CreateAsync(
                new BStockRequest(
                    product,
                    grade,
                    figures.Quantity,
                    figures.OriginalCost,
                    figures.Devaluation,
                    figures.Revalued,
                    warehouseId,
                    inspection.Id,
                    command.CustomerReturnId.Value,
                    command.RmaId.Value,
                    command.SerialNumber.Value,
                    command.LotNumber.Value,
                    command.RefurbishmentCost.Value,
                    command.SuggestedSalePrice.Value,
                    command.WorkOrderStatus.Value,
                    command.WorkOrderSteps.Value is { } steps ? GradingJson.Write(steps, GradingJson.DefaultSteps) : null,
                    command.InspectorNotes.Value),
                cancellationToken).ConfigureAwait(false);
            return new GradingOutcome(warehouseId, item.StockMovementId, item, SupplierReturnId: null);
        }

        return string.Equals(disposition, GradingDispositions.ReturnToSupplier, StringComparison.Ordinal)
            ? await ReturnToSupplierAsync(command, product, inspection, origin, figures, cancellationToken).ConfigureAwait(false)
            : new GradingOutcome(WarehouseId: null, MovementId: null, Refurbished: null, SupplierReturnId: null);
    }

    private async Task<GradingOutcome> ReturnToSupplierAsync(
        RecordGradingInspectionCommand command,
        CatalogProduct product,
        ReturnGradingInspection inspection,
        RmaStockOrigin origin,
        (decimal Quantity, decimal OriginalCost, decimal Devaluation, decimal Revalued) figures,
        CancellationToken cancellationToken)
    {
        var supplierId = command.SupplierId.Value;
        if (supplierId is not { } id || !await suppliers.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw ReturnsErrors.UnknownSupplier();
        }

        var warehouseId = await booker.WarehouseAsync(command.TargetWarehouseId.Value, TargetField, cancellationToken).ConfigureAwait(false);
        var movement = await booker.ReceiveForAsync(product.Id, figures.Quantity, warehouseId, origin, "Receipt for supplier return from inspection " + inspection.InspectionNumber, zone: null, cancellationToken).ConfigureAwait(false);
        var draft = new SupplierReturnDraft(
            id,
            warehouseId,
            RmaId: null,
            SupplierReturnReason,
            Carrier: null,
            TrackingNumber: null,
            Currency: null,
            CreditExpected: null,
            inspection.InspectionNumber,
            [new SupplierReturnDraftLine(product.Id, product.Name, figures.Quantity, figures.OriginalCost, GoodsReceiptItemId: null, RmaLineId: null, command.SerialNumber.Value, command.LotNumber.Value)]);
        var supplierReturn = await supplierReturns.CreateAsync(draft, cancellationToken).ConfigureAwait(false);
        return new GradingOutcome(warehouseId, movement, Refurbished: null, supplierReturn.Id);
    }

    private async Task<Guid> OutletWarehouseAsync(Guid? requested, CancellationToken cancellationToken)
    {
        if (requested is { } id && await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false))
        {
            return id;
        }

        var outlet = (await warehouses.ListAsync(w => w.Code == OutletWarehouseCode, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return outlet?.Id ?? await booker.WarehouseAsync(requested: null, TargetField, cancellationToken).ConfigureAwait(false);
    }

    private async Task UpdateCustomerReturnAsync(RecordGradingInspectionCommand command, ReturnGradingInspection inspection, CancellationToken cancellationToken)
    {
        if (command.CustomerReturnLineId.Value is { } lineId
            && await customerReturnLines.GetByIdAsync(lineId, cancellationToken).ConfigureAwait(false) is { } line)
        {
            line.RecordInspection(inspection.QuantityInspected, inspection.Grade, inspection.Disposition, inspection.StockMovementId, command.InspectorNotes.Value);
            customerReturnLines.Update(line);
        }

        if (command.CustomerReturnId.Value is { } returnId
            && await customerReturns.GetByIdAsync(returnId, cancellationToken).ConfigureAwait(false) is { } customerReturn
            && BeforeInspection.Contains(customerReturn.Status, StringComparer.Ordinal))
        {
            customerReturn.MarkInspected(clock.UtcNow);
            customerReturns.Update(customerReturn);
        }
    }

    private sealed record GradingOutcome(Guid? WarehouseId, Guid? MovementId, RefurbishedItem? Refurbished, Guid? SupplierReturnId);
}
