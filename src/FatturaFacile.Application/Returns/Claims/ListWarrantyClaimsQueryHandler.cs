// <copyright file="ListWarrantyClaimsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;
using MediatR;

namespace FatturaFacile.Application.Returns.Claims;

/// <summary>
/// Handles <see cref="ListWarrantyClaimsQuery"/>: the claims of the company, the newest first.
/// </summary>
/// <param name="claims">The warranty claims.</param>
/// <param name="gridQuery">The grid query.</param>
/// <param name="assembler">The assembler of the views.</param>
public sealed class ListWarrantyClaimsQueryHandler(IRepository<WarrantyClaim> claims, IGridQuery gridQuery, WarrantyClaimAssembler assembler)
    : IRequestHandler<ListWarrantyClaimsQuery, GridResult<WarrantyClaimDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<WarrantyClaimDto>> Handle(ListWarrantyClaimsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private IQueryable<WarrantyClaim> Narrow(ListWarrantyClaimsQuery request)
    {
        var source = claims.Query();
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var status = request.Status.Trim();
            source = source.Where(c => c.Status == status);
        }

        if (Guid.TryParse(request.WarrantyId, out var warrantyId))
        {
            source = source.Where(c => c.WarrantyId == warrantyId);
        }

        if (Guid.TryParse(request.RmaId, out var rmaId))
        {
            source = source.Where(c => c.RmaId == rmaId);
        }

        return source;
    }

    private async Task<GridResult<WarrantyClaimDto>> HandleCoreAsync(ListWarrantyClaimsQuery request, CancellationToken cancellationToken)
    {
        var ordered = Narrow(request).OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.ClaimNumber).ThenBy(c => c.Id);
        var result = await gridQuery.ExecuteAsync(ordered, WarrantyClaimGridColumns.Map, request.Grid, query => query, cancellationToken).ConfigureAwait(false);
        if (result.Values is { } values)
        {
            return GridResult.FromValues<WarrantyClaimDto>(values);
        }

        var page = result.Page!;
        var built = await assembler.BuildAsync([.. page.Items], cancellationToken).ConfigureAwait(false);
        return GridResult.FromPage(new GridPagedResult<WarrantyClaimDto>([.. built], page.Total, page.CurrentPage, page.PerPage));
    }
}
