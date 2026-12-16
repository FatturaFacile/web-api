// <copyright file="GetFxOptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FxHedging;
using MediatR;

namespace FatturaFacile.Application.FxHedging.Options;

/// <summary>Handles <see cref="GetFxOptionsQuery"/>.</summary>
public sealed class GetFxOptionsQueryHandler : IRequestHandler<GetFxOptionsQuery, FxOptionsDto>
{
    /// <inheritdoc/>
    public Task<FxOptionsDto> Handle(GetFxOptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return Task.FromResult(new FxOptionsDto
        {
            InstrumentTypes = FxInstrumentTypes.All,
            HedgePurposes = FxHedgePurposes.All,
            ContractStatuses = FxContractStatuses.All,
            CommercialItemTypes = FxCommercialItemTypes.All,
            AllocationStatuses = FxAllocationStatuses.All,
            RateSources = FxRateSources.All,
            EntryEvents = FxEntryEvents.All,
            EntryStatuses = FxEntryStatuses.All,
            AccountRoles = FxAccountRoles.All,
            AssetClasses = FxAssetClasses.All,
            SecurityTransactionTypes = FxSecurityTransactionTypes.All,
            CouponFrequencies = FxCouponFrequencies.All,
            PoolingTypes = FxPoolingTypes.All,
            DayCountConventions = FxDayCountConventions.All,
            PoolStatuses = FxPoolStatuses.All,
            SafeHarbourStatuses = FxSafeHarbourStatuses.All,
            SafeHarbourDirections = FxSafeHarbourDirections.All,
            SafeHarbourEnforcements = FxSafeHarbourEnforcements.All,
            FinancingCategories = FxFinancingCategories.All,
            Currencies = FxHedgingDefaults.Currencies,
            SensitivityPresets = FxHedgingDefaults.SensitivityPresets,
            HedgePolicy = new HedgePolicyDto { MinRatio = FxHedgingDefaults.HedgeMinRatio, MaxRatio = FxHedgingDefaults.HedgeMaxRatio },
            EffectivenessCorridor = new EffectivenessCorridorDto { Low = FxHedgingDefaults.EffectivenessLow, High = FxHedgingDefaults.EffectivenessHigh },
        });
    }
}
