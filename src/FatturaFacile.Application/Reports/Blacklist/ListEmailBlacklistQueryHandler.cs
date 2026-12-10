// <copyright file="ListEmailBlacklistQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Reports;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Reports.Blacklist;

/// <summary>
/// Handles <see cref="ListEmailBlacklistQuery"/>: the tenant query filter shows the entries of the company and the global ones.
/// </summary>
/// <param name="entries">The suppression list.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListEmailBlacklistQueryHandler(
    IRepository<EmailBlacklistEntry> entries,
    IGridQuery gridQuery) : IRequestHandler<ListEmailBlacklistQuery, GridResult<EmailBlacklistEntryDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<EmailBlacklistEntryDto>> Handle(ListEmailBlacklistQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<EmailBlacklistEntryDto>> HandleCoreAsync(ListEmailBlacklistQuery request, CancellationToken cancellationToken)
    {
        var result = await gridQuery.ExecuteAsync(entries.Query().OrderByDescending(e => e.CreatedAt), EmailBlacklistGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<EmailBlacklistEntryDto>(values);
        }

        var page = result.Page!;
        return GridResult.FromPage(new GridPagedResult<EmailBlacklistEntryDto>([.. page.Items.Select(EmailBlacklistPresenter.Present)], page.Total, page.CurrentPage, page.PerPage));
    }
}
