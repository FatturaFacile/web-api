// <copyright file="NodeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>An entity of the ownership tree.</summary>
public sealed record NodeDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the perimeter.</summary>
    public Guid PerimeterId { get; init; }

    /// <summary>Gets the parent node.</summary>
    public Guid? ParentNodeId { get; init; }

    /// <summary>Gets the code.</summary>
    public string Code { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the company of an internal entity.</summary>
    public Guid? CompanyTenantId { get; init; }

    /// <summary>Gets a value indicating whether the entity is outside the platform.</summary>
    public bool IsExternal { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the functional currency.</summary>
    public string FunctionalCurrency { get; init; } = string.Empty;

    /// <summary>Gets the share held by the parent.</summary>
    public string DirectOwnershipPct { get; init; } = string.Empty;

    /// <summary>Gets the share held by the holding.</summary>
    public string EffectiveOwnershipPct { get; init; } = string.Empty;

    /// <summary>Gets the non-controlling share.</summary>
    public string NciPct { get; init; } = string.Empty;

    /// <summary>Gets the consolidation method.</summary>
    public string ConsolidationMethod { get; init; } = string.Empty;

    /// <summary>Gets the acquisition date.</summary>
    public DateOnly? AcquisitionDate { get; init; }

    /// <summary>Gets the acquisition cost.</summary>
    public string AcquisitionCost { get; init; } = string.Empty;

    /// <summary>Gets the net equity at acquisition.</summary>
    public string NetEquityAtAcquisition { get; init; } = string.Empty;

    /// <summary>Gets the fair value step-up.</summary>
    public string FairValueStepup { get; init; } = string.Empty;

    /// <summary>Gets the goodwill policy.</summary>
    public string GoodwillPolicy { get; init; } = string.Empty;

    /// <summary>Gets the amortization years.</summary>
    public int? GoodwillAmortizationYears { get; init; }

    /// <summary>Gets the tax rate.</summary>
    public string TaxRatePct { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether a reporting package is loaded.</summary>
    public bool HasPackage { get; init; }

    /// <summary>Gets the source of the package.</summary>
    public string? PackageSource { get; init; }

    /// <summary>Gets a value indicating whether the package balances.</summary>
    public bool? PackageBalanced { get; init; }

    /// <summary>Gets the subsidiaries; only the ownership tree carries them.</summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public IReadOnlyList<NodeDto>? Children { get; init; }
}
