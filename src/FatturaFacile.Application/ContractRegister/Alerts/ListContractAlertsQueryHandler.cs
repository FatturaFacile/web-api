// <copyright file="ListContractAlertsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractRegister.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractRegister;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractRegister.Alerts;

/// <summary>
/// Handles <see cref="ListContractAlertsQuery"/>: each alert carries the number and the title of its contract when the contract is known.
/// </summary>
/// <param name="alerts">The alerts.</param>
/// <param name="book">The contract register book.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListContractAlertsQueryHandler(IRepository<ContractAlert> alerts, ContractRegisterBook book, IGridQuery gridQuery)
    : IRequestHandler<ListContractAlertsQuery, GridResult<ContractAlertDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractAlertDto>> Handle(ListContractAlertsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ContractAlertDto>> HandleCoreAsync(ListContractAlertsQuery request, CancellationToken cancellationToken)
    {
        var status = string.IsNullOrWhiteSpace(request.Status) ? ContractAlertStatuses.Open : request.Status;
        var source = alerts.Query().Where(a => a.Status == status).OrderBy(a => a.DueOn).ThenBy(a => a.CreatedAt);
        var result = await gridQuery.ExecuteAsync(source, ContractAlertGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractAlertDto>(values);
        }

        var page = result.Page!;
        var labels = await book.LabelsAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        var items = page.Items.Select(a => ContractRegisterPresenter.PresentAlert(a, labels)).ToArray();
        return GridResult.FromPage(new GridPagedResult<ContractAlertDto>(items, page.Total, page.CurrentPage, page.PerPage));
    }
}
