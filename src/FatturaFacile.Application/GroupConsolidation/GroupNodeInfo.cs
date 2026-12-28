// <copyright file="GroupNodeInfo.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An entity of the perimeter as the calculations see it.</summary>
public sealed record GroupNodeInfo
{
    /// <summary>Gets the node.</summary>
    public required Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public required string Name { get; init; }

    /// <summary>Gets the parent.</summary>
    public Guid? ParentId { get; init; }

    /// <summary>Gets the functional currency.</summary>
    public required string Currency { get; init; }

    /// <summary>Gets the direct percentage.</summary>
    public required decimal DirectPct { get; init; }

    /// <summary>Gets the effective percentage.</summary>
    public required decimal EffectivePct { get; init; }

    /// <summary>Gets the share of third parties.</summary>
    public required decimal NciPct { get; init; }

    /// <summary>Gets the consolidation method.</summary>
    public required string Method { get; init; }

    /// <summary>Gets the acquisition date.</summary>
    public DateOnly? AcquisitionDate { get; init; }

    /// <summary>Gets the cost.</summary>
    public required decimal AcquisitionCost { get; init; }

    /// <summary>Gets the net equity at acquisition, in the local currency.</summary>
    public required decimal NetEquityAtAcquisition { get; init; }

    /// <summary>Gets the fair value step-up.</summary>
    public required decimal FairValueStepUp { get; init; }

    /// <summary>Gets the goodwill policy.</summary>
    public required string GoodwillPolicy { get; init; }

    /// <summary>Gets the amortization years.</summary>
    public int? GoodwillYears { get; init; }

    /// <summary>Gets the tax rate.</summary>
    public required decimal TaxRatePct { get; init; }

    /// <summary>Gets the share of the balances that is aggregated: 1 full, the effective share proportional, 0 at equity.</summary>
    public decimal Share => Method switch
    {
        GroupConsolidationVocabulary.MethodFull => 1m,
        GroupConsolidationVocabulary.MethodProportional => EffectivePct / 100m,
        _ => 0m,
    };
}
