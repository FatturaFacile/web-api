// <copyright file="SaveAdrUnCatalogEntryCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.DangerousGoods.Calculation;
using FatturaFacile.Domain.DangerousGoods;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>Saves an entry.</summary>
/// <param name="catalog">The catalog dependency.</param>
/// <param name="unitOfWork">The unitOfWork dependency.</param>
/// <param name="mapper">The mapper dependency.</param>
/// <param name="tenant">The tenant dependency.</param>
public sealed class SaveAdrUnCatalogEntryCommandHandler(
    IRepository<AdrUnCatalogEntry> catalog,
    IUnitOfWork unitOfWork,
    IMapper mapper,
    ITenantProvider tenant)
    : IRequestHandler<SaveAdrUnCatalogEntryCommand, AdrUnCatalogEntryDto>
{
    /// <inheritdoc/>
    public Task<AdrUnCatalogEntryDto> Handle(SaveAdrUnCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AdrUnCatalogEntryDto> HandleCoreAsync(SaveAdrUnCatalogEntryCommand request, CancellationToken cancellationToken)
    {
        AdrUnCatalogEntry entry;
        if (request.Id is { } id)
        {
            entry = await catalog.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw DangerousGoodsErrors.NotFound("dg_catalog_entry_not_found");
            if (entry.TenantId is null)
            {
                throw DangerousGoodsErrors.Rule("dg_catalog_entry_read_only", ("un_number", entry.UnNumber));
            }
        }
        else
        {
            entry = new AdrUnCatalogEntry();
        }

        entry.UnNumber = request.UnNumber.Or(entry.UnNumber) ?? entry.UnNumber;
        entry.ProperShippingNameIt = request.ProperShippingNameIt.Or(entry.ProperShippingNameIt) ?? entry.ProperShippingNameIt;
        entry.ProperShippingNameDe = request.ProperShippingNameDe.Or(entry.ProperShippingNameDe) ?? entry.ProperShippingNameDe;
        entry.ProperShippingNameFr = request.ProperShippingNameFr.Or(entry.ProperShippingNameFr) ?? entry.ProperShippingNameFr;
        entry.ProperShippingNameEn = request.ProperShippingNameEn.Or(entry.ProperShippingNameEn) ?? entry.ProperShippingNameEn;
        entry.HazardClass = request.HazardClass.Or(entry.HazardClass) ?? entry.HazardClass;
        entry.ClassificationCode = request.ClassificationCode.Or(entry.ClassificationCode);
        entry.PackingGroup = request.PackingGroup.Or(entry.PackingGroup);
        entry.Labels = request.Labels.HasValue ? [.. request.Labels.Value ?? []] : entry.Labels;
        if (request.TunnelRestrictionCode.HasValue)
        {
            entry.TunnelRestrictionCode = AdrCodes.NormalizeTunnel(request.TunnelRestrictionCode.Value) is { } code ? "(" + code + ")" : null;
        }

        entry.TransportCategory = request.TransportCategory.Or(entry.TransportCategory) ?? entry.TransportCategory;
        entry.QuantityBasis = request.QuantityBasis.Or(entry.QuantityBasis) ?? entry.QuantityBasis;
        entry.LqMaxQuantity = request.LqMaxQuantity.Or(entry.LqMaxQuantity);
        entry.LqUnit = request.LqUnit.Or(entry.LqUnit);
        entry.EqCode = request.EqCode.Or(entry.EqCode);
        entry.SpecialProvisions = request.SpecialProvisions.HasValue ? [.. request.SpecialProvisions.Value ?? []] : entry.SpecialProvisions;
        entry.EnvironmentalHazard = request.EnvironmentalHazard.Or(entry.EnvironmentalHazard) ?? entry.EnvironmentalHazard;
        entry.RequiresTechnicalName = request.RequiresTechnicalName.Or(entry.RequiresTechnicalName) ?? entry.RequiresTechnicalName;
        entry.CatalogKey = entry.UnNumber + "-" + (entry.PackingGroup ?? "X");

        var (entryId, key, company) = (entry.Id, entry.CatalogKey, tenant.TenantId);
        if (await catalog.AnyAsync(e => e.CatalogKey == key && e.TenantId == company && e.Id != entryId, cancellationToken).ConfigureAwait(false))
        {
            throw DangerousGoodsErrors.Rule("dg_catalog_duplicate", ("key", key));
        }

        if (request.Id is null)
        {
            await catalog.AddAsync(entry, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<AdrUnCatalogEntryDto>(entry);
    }
}
