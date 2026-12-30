// <copyright file="DeleteAdrUnCatalogEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Deletes an entry.</summary>
/// <param name="catalog">The catalog dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class DeleteAdrUnCatalogEntryCommandHandler(
    IRepository<AdrUnCatalogEntry> catalog,
    IRepository<ProductDangerousProfile> profiles,
    IUnitOfWork unitOfWork)
    : IRequestHandler<DeleteAdrUnCatalogEntryCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteAdrUnCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteAdrUnCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        var entry = await catalog.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_catalog_entry_not_found");
        if (entry.TenantId is null)
        {
            throw DangerousGoodsErrors.Rule("dg_catalog_entry_read_only", ("un_number", entry.UnNumber));
        }

        var id = entry.Id;
        if (await profiles.AnyAsync(p => p.AdrUnCatalogId == id, cancellationToken).ConfigureAwait(false))
        {
            throw DangerousGoodsErrors.Rule("dg_catalog_entry_in_use", ("un_number", entry.UnNumber));
        }

        catalog.Remove(entry);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
