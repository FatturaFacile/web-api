// <copyright file="DeleteExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DataExport;

/// <summary>Deletes a recurring export.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="audit">The audit.</param>
public sealed class DeleteExportScheduleCommandHandler(IRepository<DataExportSchedule> schedules, DataExportAudit audit)
    : IRequestHandler<DeleteExportScheduleCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await schedules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DataExportErrors.ScheduleNotFound();
        schedules.Remove(schedule);
        await audit.AppendAsync(DataExportAudit.ScheduleDeleted, schedule.Id.ToString("D"), details: null, cancellationToken).ConfigureAwait(false);
        return true;
    }
}
