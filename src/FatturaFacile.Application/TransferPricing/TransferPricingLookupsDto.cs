// <copyright file="TransferPricingLookupsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.TransferPricing;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>The lookups of the transfer pricing screens; the client translates the codes.</summary>
public sealed record TransferPricingLookupsDto
{
    /// <summary>Gets the service categories.</summary>
    public IReadOnlyList<string> ServiceCategories { get; init; } = TransferPricingVocabulary.ServiceCategories;

    /// <summary>Gets the OECD methods.</summary>
    public IReadOnlyList<string> TpMethods { get; init; } = TransferPricingVocabulary.Methods;

    /// <summary>Gets the allocation drivers.</summary>
    public IReadOnlyList<string> AllocationDrivers { get; init; } = TransferPricingVocabulary.AllocationDrivers;

    /// <summary>Gets the agreement statuses.</summary>
    public IReadOnlyList<string> AgreementStatuses { get; init; } = TransferPricingVocabulary.AgreementStatuses;

    /// <summary>Gets the profit level indicators.</summary>
    public IReadOnlyList<string> ProfitLevelIndicators { get; init; } = TransferPricingVocabulary.ProfitLevelIndicators;

    /// <summary>Gets the cross-border axes.</summary>
    public IReadOnlyList<string> JurisdictionAxes { get; init; } = TransferPricingVocabulary.JurisdictionAxes;

    /// <summary>Gets the run types.</summary>
    public IReadOnlyList<string> RunTypes { get; init; } = TransferPricingVocabulary.RunTypes;

    /// <summary>Gets the run statuses.</summary>
    public IReadOnlyList<string> RunStatuses { get; init; } = TransferPricingVocabulary.RunStatuses;

    /// <summary>Gets the cost classifications.</summary>
    public IReadOnlyList<string> CostClassifications { get; init; } = TransferPricingVocabulary.CostClassifications;

    /// <summary>Gets the corridor statuses.</summary>
    public IReadOnlyList<string> CorridorStatuses { get; init; } = TransferPricingVocabulary.CorridorStatuses;

    /// <summary>Gets the dossier statuses.</summary>
    public IReadOnlyList<string> DossierStatuses { get; init; } = TransferPricingVocabulary.DossierStatuses;

    /// <summary>Gets the period kinds.</summary>
    public IReadOnlyList<string> PeriodKinds { get; init; } = TransferPricingVocabulary.PeriodKinds;

    /// <summary>Gets the defaults.</summary>
    public TransferPricingDefaultsDto Defaults { get; init; } = new(CorridorBufferPct: 10m, DefaultMarkupPct: 5m);

    /// <summary>Gets the entities of the groups.</summary>
    public IReadOnlyList<TransferPricingEntityDto> Entities { get; init; } = [];

    /// <summary>Gets the cost centers.</summary>
    public IReadOnlyList<TransferPricingCostCenterDto> CostCenters { get; init; } = [];

    /// <summary>Gets the customer contacts.</summary>
    public IReadOnlyList<TransferPricingContactDto> Contacts { get; init; } = [];

    /// <summary>Gets the currencies.</summary>
    public IReadOnlyList<string> Currencies { get; init; } = TransferPricingVocabulary.Currencies;

    /// <summary>Gets the indicator tested by default for each method.</summary>
    public IReadOnlyDictionary<string, string> PliByMethod { get; init; } = TransferPricingVocabulary.IndicatorByMethod;
}
