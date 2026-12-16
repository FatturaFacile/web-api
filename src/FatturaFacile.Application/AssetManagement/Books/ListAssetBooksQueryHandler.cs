// <copyright file="ListAssetBooksQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.AssetManagement.Common;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AssetManagement.Books;

/// <summary>Handles <see cref="ListAssetBooksQuery"/> (Laravel "AssetOperationsController::books"): the books that exist, none is created.</summary>
/// <param name="assets">The assets.</param>
/// <param name="books">The books.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListAssetBooksQueryHandler(IRepository<ManagedAsset> assets, IRepository<AssetBook> books, IMapper mapper)
    : IRequestHandler<ListAssetBooksQuery, IReadOnlyList<AssetBookDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<AssetBookDto>> Handle(ListAssetBooksQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<AssetBookDto>> HandleCoreAsync(ListAssetBooksQuery request, CancellationToken cancellationToken)
    {
        if (!await assets.AnyAsync(a => a.Id == request.AssetId, cancellationToken).ConfigureAwait(false))
        {
            throw AssetManagementErrors.AssetNotFound();
        }

        var found = await books.ListAsync(b => b.AssetId == request.AssetId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(b => b.LedgerType, StringComparer.Ordinal).Select(mapper.Map<AssetBookDto>)];
    }
}
