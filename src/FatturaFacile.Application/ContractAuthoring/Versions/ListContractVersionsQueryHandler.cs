// <copyright file="ListContractVersionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ContractAuthoring.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ContractAuthoring;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.ContractAuthoring.Versions;

/// <summary>
/// Handles <see cref="ListContractVersionsQuery"/>: the contract must exist in the company.
/// </summary>
/// <param name="catalogue">The authoring catalogue.</param>
/// <param name="versions">The document versions.</param>
/// <param name="comments">The review comments.</param>
/// <param name="gridQuery">The grid engine.</param>
public sealed class ListContractVersionsQueryHandler(
    ContractAuthoringCatalogue catalogue,
    IRepository<ContractDocumentVersion> versions,
    IRepository<ContractComment> comments,
    IGridQuery gridQuery) : IRequestHandler<ListContractVersionsQuery, GridResult<ContractDocumentVersionDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ContractDocumentVersionDto>> Handle(ListContractVersionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GridResult<ContractDocumentVersionDto>> HandleCoreAsync(ListContractVersionsQuery query, CancellationToken cancellationToken)
    {
        await catalogue.RequireContractAsync(query.Kind, query.ContractId, cancellationToken).ConfigureAwait(false);
        var kind = query.Kind;
        var contractId = query.ContractId;
        var source = versions.Query().Where(v => v.ContractKind == kind && v.ContractId == contractId).OrderByDescending(v => v.VersionNo);
        var result = await gridQuery.ExecuteAsync(source, ContractVersionGridColumns.Map, query.Grid, q => q, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<ContractDocumentVersionDto>(values);
        }

        var page = result.Page!;
        var ids = page.Items.Select(v => v.Id).ToList();
        var open = await comments.ListAsync(c => ids.Contains(c.DocumentVersionId) && c.Status == ContractComment.OpenStatus, cancellationToken).ConfigureAwait(false);
        var counts = open.GroupBy(c => c.DocumentVersionId).ToDictionary(g => g.Key, g => g.Count());
        return GridResult.FromPage(new GridPagedResult<ContractDocumentVersionDto>(
            [.. page.Items.Select(v => ContractAuthoringPresenter.PresentVersion(v, counts.GetValueOrDefault(v.Id)))],
            page.Total,
            page.CurrentPage,
            page.PerPage));
    }
}
