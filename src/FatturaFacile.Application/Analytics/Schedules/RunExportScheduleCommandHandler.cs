// <copyright file="RunExportScheduleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Runs a schedule the caller sees; its next run does not move.</summary>
/// <param name="access">The access rules.</param>
/// <param name="executor">The executor.</param>
/// <param name="mapper">The mapper.</param>
public sealed class RunExportScheduleCommandHandler(ExportScheduleAccess access, ScheduleExecutor executor, ExportScheduleMapper mapper)
    : IRequestHandler<RunExportScheduleCommand, ExportScheduleDto>
{
    /// <inheritdoc/>
    public Task<ExportScheduleDto> Handle(RunExportScheduleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ExportScheduleDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var schedule = await access.FindAsync(id, cancellationToken).ConfigureAwait(false);
        return mapper.Map(await executor.ExecuteAsync(schedule, cancellationToken).ConfigureAwait(false));
    }
}
