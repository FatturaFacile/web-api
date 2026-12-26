// <copyright file="GetExportScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Analytics.Schedules;

/// <summary>Reads one schedule.</summary>
/// <param name="access">The access rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class GetExportScheduleQueryHandler(ExportScheduleAccess access, ExportScheduleMapper mapper)
    : IRequestHandler<GetExportScheduleQuery, ExportScheduleDto>
{
    /// <inheritdoc/>
    public Task<ExportScheduleDto> Handle(GetExportScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Id, cancellationToken);
    }

    private async Task<ExportScheduleDto> HandleCoreAsync(Guid id, CancellationToken cancellationToken) =>
        mapper.Map(await access.FindAsync(id, cancellationToken).ConfigureAwait(false));
}
