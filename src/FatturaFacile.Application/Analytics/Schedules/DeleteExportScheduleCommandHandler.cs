// <copyright file="DeleteExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Analytics;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Deletes a schedule; its execution log is kept.</summary>
/// <param name="schedules">The schedules.</param>
/// <param name="access">The access rules.</param>
public sealed class DeleteExportScheduleCommandHandler(IRepository<ExportSchedule> schedules, ExportScheduleAccess access)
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
        schedules.Remove(await access.FindAsync(id, cancellationToken).ConfigureAwait(false));
        return true;
    }
}
