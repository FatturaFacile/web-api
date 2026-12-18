// <copyright file="DeleteTimeEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ProjectManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ProjectManagement.Timesheets;

/// <summary>Handles <see cref="DeleteTimeEntryCommand"/>.</summary>
/// <param name="book">The shared rules.</param>
/// <param name="entries">The time entries.</param>
public sealed class DeleteTimeEntryCommandHandler(TimeEntryBook book, IRepository<PrjTimeEntry> entries)
    : IRequestHandler<DeleteTimeEntryCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteTimeEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteTimeEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await book.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        entries.Remove(entry);
        await book.SettleAsync(entry.UserId, entry.WorkDate, [entry.TimesheetPeriodId], cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
