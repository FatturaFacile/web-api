// <copyright file="AssignInventoryCountCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Inventory.Counts;

/// <summary>
/// Handles <see cref="AssignInventoryCountCommand"/> (the legacy "CountWorkflowController::assign").
/// </summary>
/// <param name="loader">The session loader.</param>
/// <param name="sessions">The count sessions.</param>
/// <param name="guard">The authorization of the count workflow.</param>
/// <param name="audit">The audit trail.</param>
/// <param name="access">The current user.</param>
public sealed class AssignInventoryCountCommandHandler(
    InventoryCountLoader loader,
    IRepository<InventoryCountSession> sessions,
    InventoryCountGuard guard,
    InventoryCountAudit audit,
    InventoryManagerAccess access)
    : IRequestHandler<AssignInventoryCountCommand, InventoryCountSessionDto>
{
    /// <inheritdoc/>
    public Task<InventoryCountSessionDto> Handle(AssignInventoryCountCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<InventoryCountSessionDto> HandleCoreAsync(AssignInventoryCountCommand command, CancellationToken cancellationToken)
    {
        var session = await loader.SessionAsync(command.Id, cancellationToken).ConfigureAwait(false);
        await guard.EnsureAdministratorAsync(session, cancellationToken).ConfigureAwait(false);
        var assignee = command.AssignedTo.Value;
        session.Assign(assignee);
        sessions.Update(session);
        await audit.RecordAsync(
            session.Id,
            InventoryCountEvent.Assigned,
            access.UserId,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["assigned_to"] = assignee },
            lineId: null,
            cancellationToken).ConfigureAwait(false);
        return InventoryCountSessionDto.From(session, warehouse: null, lines: null, revealFirstCount: false);
    }
}
