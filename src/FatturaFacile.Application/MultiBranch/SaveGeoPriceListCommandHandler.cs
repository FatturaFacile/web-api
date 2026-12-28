// <copyright file="SaveGeoPriceListCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.MultiBranch;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.MultiBranch;

/// <summary>Handles <see cref="SaveGeoPriceListCommand"/>.</summary>
/// <param name="priceLists">The price lists.</param>
/// <param name="baseLists">The sales price lists.</param>
/// <param name="branches">The branches.</param>
/// <param name="writer">The item price writer.</param>
/// <param name="views">The price list views.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveGeoPriceListCommandHandler(
    IRepository<GeographicRegionalPriceList> priceLists,
    IRepository<PriceList> baseLists,
    IRepository<Branch> branches,
    GeoPriceOverrideWriter writer,
    GeoPriceListViews views,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveGeoPriceListCommand, GeoPriceListDto>
{
    /// <inheritdoc/>
    public Task<GeoPriceListDto> Handle(SaveGeoPriceListCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static void Apply(SaveGeoPriceListCommand request, GeographicRegionalPriceList list)
    {
        list.Code = request.Code.Value?.Trim().ToUpperInvariant() ?? list.Code;
        list.Name = request.Name.Value ?? list.Name;
        list.CurrencyCode = request.CurrencyCode.Value?.ToUpperInvariant() ?? list.CurrencyCode;
        list.BasePriceListId = request.BasePriceListId.Or(list.BasePriceListId);
        if (request.Zones.HasValue)
        {
            list.Zones = GeoZoneMatcher.Normalize(request.Zones.Value);
        }

        list.RegionalMarkupOrDiscountPct = request.RegionalMarkupOrDiscountPct.Value ?? list.RegionalMarkupOrDiscountPct;
        list.TransportZoneSurchargeType = request.TransportZoneSurchargeType.Value ?? list.TransportZoneSurchargeType;
        list.TransportZoneSurchargeValue = request.TransportZoneSurchargeValue.Value ?? list.TransportZoneSurchargeValue;
        if (request.TransportZoneWeightTiers.HasValue)
        {
            list.TransportZoneWeightTiers = [.. (request.TransportZoneWeightTiers.Value ?? []).Select(t => new GeoWeightTier(t.UpToKg, t.Amount!.Value))];
        }

        list.Priority = request.Priority.Value ?? list.Priority;
        list.ValidFrom = request.ValidFrom.Or(list.ValidFrom);
        list.ValidTo = request.ValidTo.Or(list.ValidTo);
        list.IsActive = request.IsActive.Value ?? list.IsActive;
    }

    private static void EnsureConsistent(GeographicRegionalPriceList list)
    {
        if (string.Equals(list.TransportZoneSurchargeType, GeoSurchargeTypes.PerWeightTier, StringComparison.Ordinal) && list.TransportZoneWeightTiers is not { Count: > 0 })
        {
            throw MultiBranchErrors.WeightTiersRequired();
        }

        if (string.Equals(list.TransportZoneSurchargeType, GeoSurchargeTypes.Percentage, StringComparison.Ordinal) && list.TransportZoneSurchargeValue is < 0m or > 100m)
        {
            throw MultiBranchErrors.SurchargePercentageInvalid();
        }

        if (list.ValidTo < list.ValidFrom)
        {
            throw MultiBranchErrors.ValidityWindowInvalid();
        }
    }

    private async Task<GeoPriceListDto> HandleCoreAsync(SaveGeoPriceListCommand request, CancellationToken cancellationToken)
    {
        var existing = request.Id is { } id ? await views.RequireAsync(id, cancellationToken).ConfigureAwait(false) : null;
        var list = existing ?? new GeographicRegionalPriceList();
        Apply(request, list);
        await EnsureReferencesAsync(request, list, cancellationToken).ConfigureAwait(false);
        EnsureConsistent(list);

        if (existing is null)
        {
            await priceLists.AddAsync(list, cancellationToken).ConfigureAwait(false);
        }
        else
        {
            priceLists.Update(list);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        if (request.Overrides.Value is { } rows)
        {
            await writer.ReplaceAsync(list.Id, rows, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return await views.ViewAsync(list, cancellationToken).ConfigureAwait(false);
    }

    private async Task EnsureReferencesAsync(SaveGeoPriceListCommand request, GeographicRegionalPriceList list, CancellationToken cancellationToken)
    {
        var errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
        var own = list.Id;
        var code = list.Code;
        if (request.Code.HasValue && await priceLists.AnyAsync(l => l.Code == code && l.Id != own, cancellationToken).ConfigureAwait(false))
        {
            errors["code"] = ["The code has already been taken."];
        }

        if (request.BasePriceListId.Value is { } baseId && await baseLists.GetByIdAsync(baseId, cancellationToken).ConfigureAwait(false) is null)
        {
            errors["base_price_list_id"] = ["The selected base price list id is invalid."];
        }

        var named = request.Zones.Value is null ? [] : list.Zones.BranchIds;
        for (var index = 0; index < named.Count; index++)
        {
            var branchId = Guid.Parse(named[index], CultureInfo.InvariantCulture);
            if (!await branches.AnyAsync(b => b.Id == branchId, cancellationToken).ConfigureAwait(false))
            {
                errors[string.Create(CultureInfo.InvariantCulture, $"region_canton_or_branch_list.branch_ids.{index}")] = ["The selected branch id is invalid."];
            }
        }

        if (errors.Count > 0)
        {
            throw new RequestValidationException(errors);
        }
    }
}
