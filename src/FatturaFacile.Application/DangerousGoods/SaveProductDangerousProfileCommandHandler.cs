// <copyright file="SaveProductDangerousProfileCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Saves a profile.</summary>
/// <param name="products">The products dependency.</param>
/// <param name="profiles">The profiles dependency.</param>
/// <param name="catalog">The catalog dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
public sealed class SaveProductDangerousProfileCommandHandler(
    DangerousProducts products,
    IRepository<ProductDangerousProfile> profiles,
    IRepository<AdrUnCatalogEntry> catalog,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveProductDangerousProfileCommand, ProductDangerousProfileDto>
{
    /// <inheritdoc/>
    public Task<ProductDangerousProfileDto> Handle(SaveProductDangerousProfileCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProductDangerousProfileDto> HandleCoreAsync(SaveProductDangerousProfileCommand request, CancellationToken cancellationToken)
    {
        var product = await products.FindAsync(request.ProductId, cancellationToken).ConfigureAwait(false);
        var id = product.Id;
        var existing = (await profiles.ListAsync(p => p.ProductId == id, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        var profile = existing ?? new ProductDangerousProfile { ProductId = id };
        profile.IsDangerousGood = request.IsDangerousGood.Or(profile.IsDangerousGood) ?? profile.IsDangerousGood;
        profile.AdrUnCatalogId = request.AdrUnCatalogId.Or(profile.AdrUnCatalogId);
        profile.IsLimitedQuantity = request.IsLimitedQuantity.Or(profile.IsLimitedQuantity) ?? profile.IsLimitedQuantity;
        profile.IsExceptedQuantity = request.IsExceptedQuantity.Or(profile.IsExceptedQuantity) ?? profile.IsExceptedQuantity;
        profile.SignalWord = request.SignalWord.Or(profile.SignalWord) ?? "none";
        if (request.UfiCode.HasValue)
        {
            profile.UfiCode = AdrCodes.NormalizeUfi(request.UfiCode.Value);
        }

        profile.CustomTechnicalNameIt = request.CustomTechnicalNameIt.Or(profile.CustomTechnicalNameIt);
        profile.CustomTechnicalNameDe = request.CustomTechnicalNameDe.Or(profile.CustomTechnicalNameDe);
        profile.CustomTechnicalNameFr = request.CustomTechnicalNameFr.Or(profile.CustomTechnicalNameFr);
        profile.CustomTechnicalNameEn = request.CustomTechnicalNameEn.Or(profile.CustomTechnicalNameEn);
        profile.NetExplosiveMassKg = request.NetExplosiveMassKg.Or(profile.NetExplosiveMassKg);
        profile.DensityKgL = request.DensityKgL.Or(profile.DensityKgL);
        profile.ContentPerUnit = request.ContentPerUnit.Or(profile.ContentPerUnit);
        profile.ContentUnit = request.ContentUnit.Or(profile.ContentUnit);
        profile.SwissRpcSzid = request.SwissRpcSzid.Or(profile.SwissRpcSzid);
        profile.StorageClassTrgs510 = request.StorageClassTrgs510.Or(profile.StorageClassTrgs510);
        profile.SuvaVkfNotes = request.SuvaVkfNotes.Or(profile.SuvaVkfNotes);
        profile.GhsPictograms = request.GhsPictograms.HasValue ? [.. request.GhsPictograms.Value ?? []] : profile.GhsPictograms;
        profile.HazardStatements = request.HazardStatements.HasValue ? [.. request.HazardStatements.Value ?? []] : profile.HazardStatements;
        profile.PrecautionaryStatements = request.PrecautionaryStatements.HasValue ? [.. request.PrecautionaryStatements.Value ?? []] : profile.PrecautionaryStatements;
        profile.CasNumbers = request.CasNumbers.HasValue ? [.. request.CasNumbers.Value ?? []] : profile.CasNumbers;
        profile.EcNumbers = request.EcNumbers.HasValue ? [.. request.EcNumbers.Value ?? []] : profile.EcNumbers;

        if (profile.IsDangerousGood && profile.AdrUnCatalogId is null)
        {
            throw DangerousGoodsErrors.Rule("dg_un_entry_required");
        }

        if (profile.AdrUnCatalogId is { } entryId)
        {
            var entry = await catalog.GetByIdAsync(entryId, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_catalog_entry_not_found");
            if (profile.IsLimitedQuantity && entry.LqMaxQuantity is null)
            {
                throw DangerousGoodsErrors.Rule("dg_limited_quantity_not_allowed", ("un_number", entry.UnNumber));
            }
        }

        if (existing is null)
        {
            await profiles.AddAsync(profile, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            profiles.Update(profile);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await products.ViewAsync(profile, cancellationToken).ConfigureAwait(false);
    }
}
