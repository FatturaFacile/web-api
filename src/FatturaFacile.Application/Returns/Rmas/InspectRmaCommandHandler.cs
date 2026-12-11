// <copyright file="InspectRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Application.Returns.CustomerReturns;
using FatturaFacile.Application.Returns.SupplierReturns;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Handles <see cref="InspectRmaCommand"/> (Laravel "RmaService::inspect"): every received line gets a disposition. Restock and
/// return to supplier put the goods in a warehouse of the stock ledger; scrap and refurbish move no stock. A return to supplier needs
/// a supplier of the company, and every supplier named drafts one return to that supplier with the lines sent to it.
/// </summary>
/// <param name="reader">The return reader.</param>
/// <param name="rmas">The return authorisations.</param>
/// <param name="rmaLines">The lines of the return authorisations.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="booker">The stock bookings of the returns.</param>
/// <param name="supplierReturns">The writer of the returns to the supplier.</param>
/// <param name="clock">The clock.</param>
/// <param name="events">The document events.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class InspectRmaCommandHandler(
    RmaReader reader,
    IRepository<Rma> rmas,
    IRepository<RmaLine> rmaLines,
    IRepository<Supplier> suppliers,
    RmaStockBooker booker,
    SupplierReturnWriter supplierReturns,
    IDateTimeProvider clock,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<InspectRmaCommand, RmaDto>
{
    /// <inheritdoc/>
    public Task<RmaDto> Handle(InspectRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, InspectRmaLineInput> ReadInputs(IReadOnlyList<InspectRmaLineInput> inputs, IReadOnlyList<RmaLine> lines)
    {
        var result = new Dictionary<Guid, InspectRmaLineInput>();
        for (var index = 0; index < inputs.Count; index++)
        {
            var id = inputs[index].Id.Value!.Value;
            if (!lines.Any(l => l.Id == id))
            {
                throw ReturnsErrors.LineOutsideReturn(index);
            }

            result[id] = inputs[index];
        }

        return result;
    }

    private async Task<RmaDto> HandleCoreAsync(InspectRmaCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        if (!RmaStatuses.CanMove(rma.Status, RmaStatuses.Inspected))
        {
            throw ReturnsErrors.Transition(rma.Status, RmaStatuses.Inspected);
        }

        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var inputs = ReadInputs(command.Lines.Value!, lines);
        foreach (var line in lines.Where(l => l.QuantityReceived > 0).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            var input = inputs.GetValueOrDefault(line.Id) ?? throw ReturnsErrors.NoDisposition(line.Description);
            await InspectLineAsync(rma, line, input, cancellationToken).ConfigureAwait(false);
            rmaLines.Update(line);
        }

        rma.Inspect(clock.UtcNow);
        rmas.Update(rma);
        await DraftSupplierReturnsAsync(rma, lines, cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(CreateRmaCommandHandler.EventType, rma.Id, "rma_inspected", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }

    private async Task DraftSupplierReturnsAsync(Rma rma, IReadOnlyList<RmaLine> lines, CancellationToken cancellationToken)
    {
        var routed = lines.Where(l => string.Equals(l.Disposition, RmaDispositions.ReturnToSupplier, StringComparison.Ordinal) && l.SupplierId is not null)
            .OrderBy(l => l.CreatedAt).ThenBy(l => l.Id)
            .GroupBy(l => l.SupplierId!.Value);
        foreach (var group in routed)
        {
            var warehouseId = group.First().DispositionWarehouseId ?? rma.WarehouseId;
            _ = await supplierReturns.DraftFromRmaAsync(rma, group.Key, warehouseId, [.. group], cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task InspectLineAsync(Rma rma, RmaLine line, InspectRmaLineInput input, CancellationToken cancellationToken)
    {
        var inspected = ReturnEligibilityCalculator.Fourth(input.QuantityInspected.Value ?? line.QuantityReceived);
        if (inspected <= 0 || inspected > line.QuantityReceived)
        {
            throw ReturnsErrors.InspectedTooMuch(line.Description);
        }

        var disposition = input.Disposition.Value!;
        var supplierId = input.SupplierId.Value;
        if (string.Equals(disposition, RmaDispositions.ReturnToSupplier, StringComparison.Ordinal)
            && (supplierId is not { } id || !await suppliers.AnyAsync(s => s.Id == id, cancellationToken).ConfigureAwait(false)))
        {
            throw ReturnsErrors.NoSupplier(line.Description);
        }

        Guid? movementId = null;
        Guid? warehouseId = null;
        if (RmaDispositions.Stocking.Contains(disposition, StringComparer.Ordinal))
        {
            warehouseId = await booker.WarehouseAsync(input.WarehouseId.Value ?? rma.WarehouseId, cancellationToken).ConfigureAwait(false);
            movementId = await booker.ReceiveAsync(line.ProductId, inspected, warehouseId.Value, rma.Id, "Customer return " + rma.RmaNumber, cancellationToken).ConfigureAwait(false);
        }

        line.RecordInspection(inspected, disposition, supplierId, input.Notes.Value, warehouseId, movementId);
    }
}
