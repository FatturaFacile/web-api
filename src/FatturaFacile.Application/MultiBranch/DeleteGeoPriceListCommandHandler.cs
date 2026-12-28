// <copyright file="DeleteGeoPriceListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="DeleteGeoPriceListCommand"/>.</summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="overrides">The item prices.</param>
/// <param name="branches">The branches.</param>
/// <param name="views">The price list views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteGeoPriceListCommandHandler(
    IRepository<GeographicRegionalPriceList> priceLists,
    IRepository<GeographicPriceListItemOverride> overrides,
    IRepository<Branch> branches,
    GeoPriceListViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteGeoPriceListCommand, bool>
{
    /// <inheritdoc/>
    public Task<bool> Handle(DeleteGeoPriceListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<bool> HandleCoreAsync(DeleteGeoPriceListCommand request, CancellationToken cancellationToken)
    {
        var list = await views.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var id = list.Id;
        if (await branches.AnyAsync(b => b.DefaultGeoPriceListId == id, cancellationToken).ConfigureAwait(false))
        {
            throw MultiBranchErrors.PriceListInUse();
        }

        foreach (var row in await overrides.ListAsync(o => o.GeoPriceListId == id, cancellationToken).ConfigureAwait(false))
        {
            overrides.Remove(row);
        }

        priceLists.Remove(list);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return true;
    }
}
