// <copyright file="ListAuditLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.AiGovernance;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AiGovernance.AuditLogs;

/// <summary>
/// Handles <see cref="ListAuditLogsQuery"/>.
/// </summary>
/// <param name="logs">The register.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListAuditLogsQueryHandler(IRepository<AiAuditLog> logs, IGridQuery gridQuery)
    : IRequestHandler<ListAuditLogsQuery, GridResult<AuditLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AuditLogDto>> Handle(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<AuditLogDto>> HandleCoreAsync(ListAuditLogsQuery request, CancellationToken cancellationToken)
    {
        var selection = request.Filter.Apply(logs.Query()).OrderByDescending(l => l.ChainSequence);
        var result = await gridQuery.ExecuteAsync(selection, AuditLogListing.Columns, request.Grid, page => page, cancellationToken).ConfigureAwait(false);
        return result.Map(AuditLogDto.From);
    }
}
