// <copyright file="CreateCmmsSparePartCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Assets;
using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Handles <see cref="CreateCmmsSparePartCommand"/>.</summary>
/// <param name="assets">The asset reader.</param>
/// <param name="book">The spare part reader.</param>
/// <param name="spareParts">The spare parts.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateCmmsSparePartCommandHandler(
    CmmsAssetBook assets,
    CmmsSparePartBook book,
    IRepository<CmmsSparePart> spareParts,
    IRepository<CatalogProduct> products,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateCmmsSparePartCommand, CmmsSparePartDto>
{
    /// <inheritdoc/>
    public Task<CmmsSparePartDto> Handle(CreateCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CmmsSparePartDto> HandleCoreAsync(CreateCmmsSparePartCommand request, CancellationToken cancellationToken)
    {
        var assetId = (await assets.RequireAsync(request.AssetId!.Value, cancellationToken).ConfigureAwait(false)).Id;
        var productId = request.ProductId!.Value;
        if (!await products.AnyAsync(x => x.Id == productId, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.ProductInvalid("product_id");
        }

        if (await spareParts.AnyAsync(x => x.AssetId == assetId && x.ProductId == productId, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.SparePartDuplicate();
        }

        var part = new CmmsSparePart { AssetId = assetId, ProductId = productId };
        part.EnsureIdentity();
        await book.ApplyAsync(part, request, cancellationToken).ConfigureAwait(false);
        await spareParts.AddAsync(part, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await book.DescribeAsync(part, cancellationToken).ConfigureAwait(false);
    }
}
