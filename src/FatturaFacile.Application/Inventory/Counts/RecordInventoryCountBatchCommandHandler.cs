// <copyright file="RecordInventoryCountBatchCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="RecordInventoryCountBatchCommand"/> (the legacy "CountWorkflowController::recordBatch"): an entry that breaks a
/// rule is reported as rejected and does not stop the others.
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="recorder">The count recorder.</param>
/// <param name="access">The current user.</param>
public sealed class RecordInventoryCountBatchCommandHandler(InventoryCountLoader loader, InventoryCountRecorder recorder, InventoryManagerAccess access)
    : IRequestHandler<RecordInventoryCountBatchCommand, IReadOnlyList<InventoryCountBatchResultDto>>
{
    /// <summary>
    /// The outcome of an entry that was recorded.
    /// </summary>
    public const string Recorded = "recorded";

    /// <summary>
    /// The outcome of an entry that sent its line back for a recount.
    /// </summary>
    public const string RecountRequired = "recount_required";

    /// <summary>
    /// The outcome of an entry that broke a rule.
    /// </summary>
    public const string Rejected = "rejected";

    /// <inheritdoc/>
    public Task<IReadOnlyList<InventoryCountBatchResultDto>> Handle(RecordInventoryCountBatchCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InventoryCountBatchResultDto>> HandleCoreAsync(RecordInventoryCountBatchCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        InventoryCountGuard.EnsureCountable(session);
        var results = new List<InventoryCountBatchResultDto>();
        foreach (var entry in command.Entries.Value!)
        {
            var clientId = entry.ClientEntryId.Value!.Value;
            var lineId = entry.SessionLineId.Value!.Value;
            try
            {
                var record = new CountRecord(lineId, entry.CountedQuantity.Value!.Value, clientId, entry.Notes.Value, command.DeviceId.Value);
                var line = await recorder.RecordAsync(session, record, access.UserId, cancellationToken).ConfigureAwait(false);
                results.Add(new InventoryCountBatchResultDto(clientId, lineId, line.RecountRequired ? RecountRequired : Recorded, line.RecountCount, Message: null));
            }
            catch (BusinessRuleViolationException violation)
            {
                results.Add(new InventoryCountBatchResultDto(clientId, lineId, Rejected, RecountRound: null, violation.Message));
            }
        }

        return results;
    }
}
