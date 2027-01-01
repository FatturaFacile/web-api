// <copyright file="ReturnConsignmentCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.ConsignmentStock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using MediatR;

namespace FatturaFacile.Application.ConsignmentStock;

/// <summary>
/// Handles <see cref="ReturnConsignmentCommand"/>.
/// </summary>
/// <param name="agreements">The agreements.</param>
/// <param name="lots">The lots.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="ledger">The ledger.</param>
/// <param name="mover">The mover.</param>
/// <param name="views">The views.</param>
/// <param name="register">The register.</param>
/// <param name="registrar">The registrar.</param>
/// <param name="noteLines">The noteLines.</param>
/// <param name="noteDispatcher">The noteDispatcher.</param>
/// <param name="calendar">The calendar.</param>
/// <param name="tenantProvider">The tenantProvider.</param>
/// <param name="unitOfWork">The unitOfWork.</param>
public sealed class ReturnConsignmentCommandHandler(
    IRepository<ConsignmentAgreement> agreements,
    IRepository<ConsignmentLotPosition> lots,
    IRepository<Warehouse> warehouses,
    ConsignmentLedger ledger,
    ConsignmentStockMover mover,
    ConsignmentViews views,
    ConsignmentRegisterWriter register,
    DeliveryNoteRegistrar registrar,
    DeliveryNoteLineStore noteLines,
    DeliveryNoteDispatcher noteDispatcher,
    ITenantCalendar calendar,
    ITenantProvider tenantProvider,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ReturnConsignmentCommand, ConsignmentMovementResultDto>
{
    /// <inheritdoc/>
    public Task<ConsignmentMovementResultDto> Handle(ReturnConsignmentCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static List<LotAllocation> Allocate(IReadOnlyList<ConsignmentLotPosition> open, IReadOnlyList<ReturnLineInput> lines)
    {
        // Quantities already taken by earlier lines of the request, so two lines cannot return the same goods twice.
        var taken = new Dictionary<Guid, decimal>();
        var allocations = new List<LotAllocation>();
        foreach (var line in lines)
        {
            var quantity = line.Quantity.GetValueOrDefault();
            if (line.LotPositionId is null && line.ProductId is null)
            {
                throw ConsignmentViolations.Rule("LINE_NEEDS_PRODUCT_OR_LOT");
            }

            var candidates = open.Where(l => line.LotPositionId is { } lotId ? l.Id == lotId : l.ProductId == line.ProductId).ToList();
            if (line.LotPositionId is not null && candidates.Count == 0)
            {
                throw ConsignmentStockErrors.LotNotOpen();
            }

            var balances = ConsignmentLedger.Balances(candidates)
                .Select(b => b with { RemainingQuantity = b.RemainingQuantity - taken.GetValueOrDefault(b.LotId) })
                .Where(b => b.RemainingQuantity > 0m)
                .ToList();
            foreach (var allocation in FifoAllocator.Allocate(balances, quantity))
            {
                taken[allocation.LotPositionId] = taken.GetValueOrDefault(allocation.LotPositionId) + allocation.Quantity;
                allocations.Add(allocation);
            }
        }

        return allocations;
    }

    private async Task<Warehouse> DestinationAsync(Guid? warehouseId, CancellationToken cancellationToken)
    {
        if (warehouseId is not { } id)
        {
            throw ConsignmentViolations.Rule("DESTINATION_WAREHOUSE_REQUIRED");
        }

        return await warehouses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.UnknownReference("destination_warehouse_id");
    }

    private async Task<DeliveryNote> IssueNoteAsync(
        ConsignmentAgreement agreement,
        ReturnConsignmentCommand request,
        IReadOnlyList<LotAllocation> allocations,
        CancellationToken cancellationToken)
    {
        var items = await views.ProductsAsync(allocations.Select(a => a.ProductId), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var transport = new DeliveryNoteTransport(
            WarehouseId: agreement.VirtualWarehouseId,
            TransportReason: "consignment_return",
            ShowPrices: false,
            Notes: request.Notes);
        var note = await registrar.RegisterAsync(agreement.PartnerId, today, salesOrderId: null, transport, fallbackShippingAddress: null, fallbackNotes: null, cancellationToken).ConfigureAwait(false);
        note.AssignTenant(tenantProvider.TenantId);
        note.MarkAsConsignment();
        var inputs = allocations
            .Select(a => new DeliveryNoteLineInput(
                SalesOrderItemId: null,
                a.ProductId,
                items.GetValueOrDefault(a.ProductId)?.Name ?? a.ProductId.ToString(),
                a.Quantity,
                a.UnitPrice,
                a.TaxRate,
                items.GetValueOrDefault(a.ProductId)?.UnitMeasure))
            .ToList();
        await noteLines.AddAsync(note, inputs, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await noteDispatcher.DispatchAsync(note, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return note;
    }

    private async Task<ConsignmentMovementResultDto> HandleCoreAsync(ReturnConsignmentCommand request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(request.AgreementId, cancellationToken).ConfigureAwait(false)
            ?? throw ConsignmentStockErrors.AgreementNotFound();
        var open = await ledger.OpenLotsAsync(agreement.Id, productId: null, cancellationToken).ConfigureAwait(false);
        if (string.Equals(agreement.Status, ConsignmentVocabulary.Terminated, StringComparison.Ordinal) && open.Count == 0)
        {
            throw ConsignmentViolations.Rule("AGREEMENT_NOT_ACTIVE");
        }

        var outbound = ConsignmentRules.IsOutbound(agreement.Direction);
        var destination = outbound ? await DestinationAsync(request.DestinationWarehouseId, cancellationToken).ConfigureAwait(false) : null;
        var allocations = Allocate(open, request.Lines);
        var note = await IssueNoteAsync(agreement, request, allocations, cancellationToken).ConfigureAwait(false);
        var touched = new Dictionary<Guid, ConsignmentLotPosition>();
        foreach (var allocation in allocations)
        {
            var lot = await lots.GetByIdAsync(allocation.LotPositionId, cancellationToken).ConfigureAwait(false)
                ?? throw ConsignmentStockErrors.LotNotFound();
            ledger.GiveBack(lot, allocation.Quantity);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (agreement.VirtualWarehouseId is { } source)
            {
                if (destination is null)
                {
                    await mover.DischargeAsync(allocation.ProductId, source, allocation.Quantity, agreement.Id, cancellationToken).ConfigureAwait(false);
                }
                else
                {
                    await mover.TransferAsync(allocation.ProductId, source, destination, allocation.Quantity, agreement.Id, cancellationToken).ConfigureAwait(false);
                }
            }

            var movement = new ConsignmentMovement(ConsignmentVocabulary.Return, lot.Id, allocation.ProductId, note.Date)
            {
                BatchOrSerialNumber = allocation.BatchOrSerialNumber,
                Returned = allocation.Quantity,
                DdtNumber = note.DdtNumber,
                DdtDate = note.Date,
            };
            await register.RecordAsync(agreement, movement, cancellationToken).ConfigureAwait(false);
            touched[lot.Id] = lot;
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var result = await views.LotsAsync([.. touched.Values], cancellationToken).ConfigureAwait(false);
        return new ConsignmentMovementResultDto(note.Id, note.DdtNumber, result);
    }
}
