// <copyright file="GetLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AdventureParks.Common;
using FatturaFacile.Application.AdventureParks.Workshops;
using FatturaFacile.Domain.AdventureParks;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.Lookups;

/// <summary>
/// Handles <see cref="GetLookupsQuery"/>.
/// </summary>
/// <param name="settings">The parameters of the park.</param>
/// <param name="catalogue">The workshops.</param>
public sealed class GetLookupsQueryHandler(ParkSettingsReader settings, WorkshopCatalogue catalogue) : IRequestHandler<GetLookupsQuery, LookupsDto>
{
    /// <inheritdoc/>
    public Task<LookupsDto> Handle(GetLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private static List<LookupKeyDto> Keys(IReadOnlyList<string> items) => [.. items.Select(item => new LookupKeyDto(item))];

    private async Task<LookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var park = await settings.GetAsync(cancellationToken).ConfigureAwait(false);
        var workshops = await catalogue.AllAsync(cancellationToken).ConfigureAwait(false);
        return new LookupsDto(
            [.. AdventureParksDefaults.SizeTable.Select(r => new SizeLookupDto(r.Size, r.MinHeightCm, r.MaxHeightCm, r.MinWeightKg, r.MaxWeightKg))],
            PpeCategories.All,
            PpeStatuses.All,
            PpeSizes.All,
            InspectionTypes.All,
            InspectionOutcomes.All,
            TicketStatuses.All,
            PaymentStatuses.All,
            SchoolBookingStatuses.All,
            park.WristbandPalette,
            new ParkConfigLookupDto(park.BufferMinutes, park.TeacherFreeRatio, park.TeacherFreePerDisabled, park.PicnicCapacity),
            [.. workshops.Select(WorkshopDto.From)],
            Keys(AdventureParksDefaults.DailyCheckItems),
            Keys(AdventureParksDefaults.AnnualCheckItems),
            new WaiverLookupDto(park.WaiverVersionId, AdventureParksDefaults.WaiverLocales));
    }
}
