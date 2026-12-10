// <copyright file="ListTenantAccessRequestsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Admin;

/// <summary>
/// Handles <see cref="ListTenantAccessRequestsQuery"/>.
/// </summary>
/// <param name="requests">The access request repository.</param>
/// <param name="directory">The platform directory.</param>
/// <param name="gridQuery">The grid executor.</param>
/// <param name="assembler">The DTO assembler.</param>
public sealed class ListTenantAccessRequestsQueryHandler(
    IRepository<TenantAccessRequest> requests,
    IPlatformAdminDirectory directory,
    IGridQuery gridQuery,
    TenantAccessRequestAssembler assembler) : IRequestHandler<ListTenantAccessRequestsQuery, GridResult<TenantAccessRequestDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TenantAccessRequestDto>> Handle(ListTenantAccessRequestsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TenantAccessRequestDto>> HandleCoreAsync(ListTenantAccessRequestsQuery request, CancellationToken cancellationToken)
    {
        var status = request.Status ?? TenantAccessRequestStatuses.Pending;
        var verified = directory.VerifiedUserIds();
        var source = requests.Query()
            .Where(r => r.Status == status && verified.Contains(r.UserId))
            .OrderBy(r => r.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, TenantAccessRequestGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<TenantAccessRequestDto>(values);
        }

        var page = result.Page!;
        var rows = await assembler.AssembleAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<TenantAccessRequestDto>(rows, page.Total, page.CurrentPage, page.PerPage));
    }
}
