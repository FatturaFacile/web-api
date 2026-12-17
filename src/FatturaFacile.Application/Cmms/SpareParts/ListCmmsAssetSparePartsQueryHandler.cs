// <copyright file="ListCmmsAssetSparePartsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Handles <see cref="ListCmmsAssetSparePartsQuery"/>.</summary>
/// <param name="assets">The asset reader.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="book">The spare part reader.</param>
public sealed class ListCmmsAssetSparePartsQueryHandler(CmmsAssetBook assets, IRepository<CmmsSparePart> spareParts, CmmsSparePartBook book)
    : IRequestHandler<ListCmmsAssetSparePartsQuery, IReadOnlyList<CmmsSparePartDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<CmmsSparePartDto>> Handle(ListCmmsAssetSparePartsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<CmmsSparePartDto>> HandleCoreAsync(ListCmmsAssetSparePartsQuery request, CancellationToken cancellationToken)
    {
        var id = (await assets.RequireAsync(request.AssetId, cancellationToken).ConfigureAwait(false)).Id;
        var rows = await spareParts.ListAsync(x => x.AssetId == id, cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync([.. rows.OrderBy(x => x.CreatedAt)], cancellationToken).ConfigureAwait(false);
    }
}
