// <copyright file="GetLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DebtCollection;
using MediatR;

namespace FatturaFacile.Application.DebtCollection.Lookups;

/// <summary>Handles <see cref="GetLookupsQuery"/>.</summary>
public sealed class GetLookupsQueryHandler : IRequestHandler<GetLookupsQuery, LookupsDto>
{
    /// <inheritdoc/>
    public Task<LookupsDto> Handle(GetLookupsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new LookupsDto
        {
            Levels = DebtCollectionLookups.Levels,
            Channels = DunningChannels.All,
            Jurisdictions = DebtJurisdictions.All,
            ExclusionTypes = DebtCollectionLookups.ExclusionTypes,
            NoticeKinds = DebtCollectionLookups.NoticeKinds,
            NoticeStatuses = DebtCollectionLookups.NoticeStatuses,
            ReceiptKinds = DebtCollectionLookups.ReceiptKinds,
            InterestBases = InterestBases.All,
            InterestKinds = InterestKinds.All,
            Currencies = DebtCollectionLookups.Currencies,
            PlanStatuses = DebtCollectionLookups.PlanStatuses,
            TemplateCodes = DebtCollectionLookups.TemplateCodes,
        });
    }
}
