// <copyright file="ListAccessLogsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.AccessAdmin;

/// <summary>Handles <see cref="ListAccessLogsQuery"/>.</summary>
/// <param name="logs">The access log.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListAccessLogsQueryHandler(
    IRepository<AssociationAccessLog> logs,
    IGridQuery gridQuery)
    : IRequestHandler<ListAccessLogsQuery, GridResult<AccessLogDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<AccessLogDto>> Handle(ListAccessLogsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private Task<GridResult<AccessLogDto>> HandleCoreAsync(ListAccessLogsQuery request, CancellationToken cancellationToken)
    {

        var source = logs.Query();
        if (request.AreaId is { } areaId)
        {
            source = source.Where(l => l.AreaId == areaId);
        }

        if (request.MemberId is { } memberId)
        {
            source = source.Where(l => l.MemberId == memberId);
        }

        if (!string.IsNullOrWhiteSpace(request.Decision))
        {
            source = source.Where(l => l.Decision == request.Decision);
        }

        return gridQuery.ExecuteAsync(
            source.OrderByDescending(l => l.OccurredAt).ThenByDescending(l => l.Id),
            AccessLogListing.Columns,
            request.Grid,
            page => page.Select(l => new AccessLogDto(l.Id, l.DeviceId, l.AreaId, l.MemberId, l.CredentialId, l.Direction, l.Decision, l.ReasonCode, l.OccurredAt)),
            cancellationToken);
    }
}
