// <copyright file="ListTenantBackupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.TenantBackups;
using MediatR;

namespace FatturaFacile.Application.TenantBackups;

/// <summary>
/// Handles <see cref="ListTenantBackupsQuery"/>: the grid engine pages, sorts and filters the backups, newest first.
/// </summary>
/// <param name="backups">The backups.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListTenantBackupsQueryHandler(IRepository<TenantBackup> backups, IGridQuery gridQuery)
    : IRequestHandler<ListTenantBackupsQuery, GridResult<TenantBackupDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<TenantBackupDto>> Handle(ListTenantBackupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<TenantBackupDto>> HandleCoreAsync(ListTenantBackupsQuery request, CancellationToken cancellationToken)
    {
        var source = backups.Query().OrderByDescending(b => b.CreatedAt).ThenByDescending(b => b.Id);
        var result = await gridQuery.ExecuteAsync(source, TenantBackupGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<TenantBackupDto>(values);
        }

        var page = result.Page!;
        var views = page.Items.Select(TenantBackupPresenter.Present).ToList();
        return GridResult.FromPage(new GridPagedResult<TenantBackupDto>(views, page.Total, page.CurrentPage, page.PerPage));
    }
}
