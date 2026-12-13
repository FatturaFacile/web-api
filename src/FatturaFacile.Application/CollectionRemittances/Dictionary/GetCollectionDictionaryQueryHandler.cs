// <copyright file="GetCollectionDictionaryQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.CollectionRemittances.Common;
using FatturaFacile.Domain.CollectionRemittances;
using MediatR;

namespace FatturaFacile.Application.CollectionRemittances.Dictionary;

/// <summary>Handles <see cref="GetCollectionDictionaryQuery"/>.</summary>
/// <param name="company">The company.</param>
public sealed class GetCollectionDictionaryQueryHandler(CollectionCompany company) : IRequestHandler<GetCollectionDictionaryQuery, CollectionDictionaryDto>
{
    /// <inheritdoc/>
    public async Task<CollectionDictionaryDto> Handle(GetCollectionDictionaryQuery request, CancellationToken cancellationToken)
    {
        var (country, _) = await company.ReadAsync(cancellationToken).ConfigureAwait(false);
        return new CollectionDictionaryDto(
            country,
            CollectionBatchTypes.For(country),
            MandateSchemes.All,
            MandateSequenceTypes.All,
            MandateStatuses.All,
            CreditFacilityTypes.All,
            AccountingModes.All,
            CollectionBatchStatuses.All,
            CollectionItemStatuses.All,
            CollectionReturnCodes.ReturnTypes,
            CollectionReturnCodes.RTransactions,
            CollectionReturnCodes.RiskStatuses,
            TrafficLights.All,
            CollectionBatchTypes.ReturnFormats(country),
            ReturnReasonCatalog.All);
    }
}
