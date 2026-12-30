// <copyright file="ReceiveInspectRmaCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Common;
using FatturaFacile.Application.RmaEngine.Eligibility;
using FatturaFacile.Application.RmaEngine.Lifecycle;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.RmaEngine;
using MediatR;

namespace FatturaFacile.Application.RmaEngine.Inspection;

/// <summary>
/// Receives the returned goods and inspects them line by line (Laravel "ReceiveAndInspectRmaItemsHandler"). The first call of an approved
/// return receives it; a call that carries dispositions inspects it and books the stock.
/// </summary>
/// <param name="reader">The reader of the returns.</param>
/// <param name="rmaLines">The lines of the returns.</param>
/// <param name="logs">The inspection logs.</param>
/// <param name="documents">The linked documents.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="stock">The stock booking of the inspection.</param>
/// <param name="machine">The state machine.</param>
/// <param name="tenants">The tenant of the request.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReceiveInspectRmaCommandHandler(
    RmaAuthorizationReader reader,
    IRepository<RmaAuthorizationLine> rmaLines,
    IRepository<RmaInspectionLog> logs,
    IRepository<RmaLinkedDocument> documents,
    IRepository<Warehouse> warehouses,
    RmaInspectionStock stock,
    RmaStateMachine machine,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork) : IRequestHandler<ReceiveInspectRmaCommand, RmaAuthorizationDto>
{
    /// <summary>The channel of an operator on the web workbench.</summary>
    public const string WebSource = "web";

    /// <inheritdoc/>
    public Task<RmaAuthorizationDto> Handle(ReceiveInspectRmaCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static Dictionary<Guid, RmaInspectionLineInput> ReadInputs(ReceiveInspectRmaCommand command, IReadOnlyList<RmaAuthorizationLine> lines)
    {
        var inputs = new Dictionary<Guid, RmaInspectionLineInput>();
        foreach (var input in command.Lines.Value ?? [])
        {
            var id = input.LineId.Value!.Value;
            if (lines.All(l => l.Id != id))
            {
                throw RmaEngineErrors.ForeignInspectionLine();
            }

            inputs[id] = input;
        }

        return inputs;
    }

    private static string? Photos(RmaAuthorizationLine line, RmaInspectionLineInput input)
    {
        var current = line.PhotoAttachments is null ? [] : JsonSerializer.Deserialize<List<RmaPhoto>>(line.PhotoAttachments) ?? [];
        current.AddRange((input.Photos.Value ?? []).Select(p => p.ToPhoto()));
        return current.Count == 0 ? null : JsonSerializer.Serialize(current);
    }

    private async Task<RmaAuthorizationDto> HandleCoreAsync(ReceiveInspectRmaCommand command, CancellationToken cancellationToken)
    {
        var rma = await reader.RequireAsync(command.Id, cancellationToken).ConfigureAwait(false);
        var lines = await rmaLines.ListAsync(l => l.RmaId == rma.Id, cancellationToken).ConfigureAwait(false);
        var inputs = ReadInputs(command, lines);
        var source = command.Source.Value ?? WebSource;
        if (command.WarehouseId.Value is { } warehouseId)
        {
            if (!await warehouses.AnyAsync(w => w.Id == warehouseId, cancellationToken).ConfigureAwait(false))
            {
                throw RmaEngineErrors.UnknownWarehouse();
            }

            rma.SetWarehouse(warehouseId);
        }

        // Booking the stock saves as it goes: the transaction keeps a refused line from leaving a part behind.
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            await ProcessAsync(rma, lines, inputs, command, source, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
        }

        return await reader.ShowAsync(rma, cancellationToken).ConfigureAwait(false);
    }

    private async Task ProcessAsync(RmaAuthorization rma, IReadOnlyList<RmaAuthorizationLine> lines, Dictionary<Guid, RmaInspectionLineInput> inputs, ReceiveInspectRmaCommand command, string source, CancellationToken cancellationToken)
    {
        if (string.Equals(rma.Status, RmaEngineStatuses.Approved, StringComparison.Ordinal) || string.Equals(rma.Status, RmaEngineStatuses.InTransit, StringComparison.Ordinal))
        {
            await ReceiveAsync(rma, lines, inputs, source, cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(rma.Status, RmaEngineStatuses.Received, StringComparison.Ordinal) && inputs.Values.Any(i => !string.IsNullOrEmpty(i.Disposition.Value)))
        {
            await InspectAsync(rma, lines, inputs, command, source, cancellationToken).ConfigureAwait(false);
        }

        if (!string.Equals(rma.Status, RmaEngineStatuses.Received, StringComparison.Ordinal) && !string.Equals(rma.Status, RmaEngineStatuses.Inspected, StringComparison.Ordinal))
        {
            throw RmaEngineErrors.CannotReceive(rma.Status);
        }
    }

    private async Task ReceiveAsync(RmaAuthorization rma, IReadOnlyList<RmaAuthorizationLine> lines, Dictionary<Guid, RmaInspectionLineInput> inputs, string source, CancellationToken cancellationToken)
    {
        var any = false;
        foreach (var line in lines.OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            var received = RmaRounding.Fourth(inputs.GetValueOrDefault(line.Id)?.ReceivedQty.Value ?? line.ApprovedQty);
            if (received < 0 || received > line.ApprovedQty)
            {
                throw RmaEngineErrors.ReceivedTooMuch(line.Description);
            }

            any = any || received > 0;
            line.RecordReceipt(received);
            rmaLines.Update(line);
            if (received > 0)
            {
                _ = await AddLogAsync(rma, line, RmaInspectionLog.ActionReceive, source, received, cancellationToken).ConfigureAwait(false);
            }
        }

        if (!any)
        {
            throw RmaEngineErrors.NothingReceived();
        }

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = source };
        await machine.TransitionAsync(rma, RmaEngineStatuses.Received, currentUser.UserId, metadata, cancellationToken).ConfigureAwait(false);
    }

    private async Task InspectAsync(RmaAuthorization rma, IReadOnlyList<RmaAuthorizationLine> lines, Dictionary<Guid, RmaInspectionLineInput> inputs, ReceiveInspectRmaCommand command, string source, CancellationToken cancellationToken)
    {
        foreach (var line in lines.Where(l => l.ReceivedQty > 0).OrderBy(l => l.CreatedAt).ThenBy(l => l.Id))
        {
            var input = inputs.GetValueOrDefault(line.Id);
            var disposition = input?.Disposition.Value;
            if (input is null || string.IsNullOrEmpty(disposition))
            {
                throw RmaEngineErrors.DispositionMissing(line.Description);
            }

            var outcome = await stock.BookAsync(rma, line, disposition, input.SupplierId.Value, input.WarehouseId.Value ?? command.WarehouseId.Value, cancellationToken).ConfigureAwait(false);
            line.RecordInspection(disposition, outcome.WarehouseId, input.Notes.Value, outcome.SupplierId ?? input.SupplierId.Value, Photos(line, input));
            rmaLines.Update(line);
            var log = await AddLogAsync(rma, line, RmaInspectionLog.ActionInspect, source, line.ReceivedQty, cancellationToken).ConfigureAwait(false);
            var logPhotos = input.Photos.Value is { Count: > 0 } sent ? JsonSerializer.Serialize(sent.Select(p => p.ToPhoto())) : null;
            log.RecordOutcome(disposition, logPhotos, input.Notes.Value, outcome.MovementId, outcome.SupplierReturnId);
            await LinkAsync(rma, line, disposition, outcome, log.Id, cancellationToken).ConfigureAwait(false);
        }

        var metadata = new Dictionary<string, object?>(StringComparer.Ordinal) { ["source"] = source };
        await machine.TransitionAsync(rma, RmaEngineStatuses.Inspected, currentUser.UserId, metadata, cancellationToken).ConfigureAwait(false);
    }

    private async Task<RmaInspectionLog> AddLogAsync(RmaAuthorization rma, RmaAuthorizationLine line, string action, string source, decimal quantity, CancellationToken cancellationToken)
    {
        var log = new RmaInspectionLog(rma.Id, line.Id, action, source, quantity, currentUser.UserId);
        log.AssignTenant(tenants.TenantId);
        await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        return log;
    }

    private async Task LinkAsync(RmaAuthorization rma, RmaAuthorizationLine line, string disposition, RmaStockOutcome outcome, Guid logId, CancellationToken cancellationToken)
    {
        if (outcome.MovementId is { } movementId)
        {
            var meta = JsonSerializer.Serialize(new Dictionary<string, string>(StringComparer.Ordinal) { ["disposition"] = disposition, ["inspection_log_id"] = logId.ToString("D") });
            var movement = new RmaLinkedDocument(rma.Id, RmaEngineDocumentTypes.StockMovement, rma.RmaNumber, meta);
            movement.AssignTenant(tenants.TenantId);
            movement.Link(line.Id, movementId, amount: null);
            await documents.AddAsync(movement, cancellationToken).ConfigureAwait(false);
        }

        if (outcome.SupplierReturnId is { } returnId)
        {
            var meta = JsonSerializer.Serialize(new Dictionary<string, string?>(StringComparer.Ordinal) { ["supplier_id"] = outcome.SupplierId?.ToString("D") });
            var supplierReturn = new RmaLinkedDocument(rma.Id, RmaEngineDocumentTypes.SupplierReturn, outcome.SupplierReturnNumber, meta);
            supplierReturn.AssignTenant(tenants.TenantId);
            supplierReturn.Link(line.Id, returnId, amount: null);
            await documents.AddAsync(supplierReturn, cancellationToken).ConfigureAwait(false);
        }
    }
}
