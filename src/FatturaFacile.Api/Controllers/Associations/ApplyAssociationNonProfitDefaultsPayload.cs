// <copyright file="ApplyAssociationNonProfitDefaultsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Api.Controllers.Associations;

/// <summary>The defaults to create.</summary>
public sealed record ApplyAssociationNonProfitDefaultsPayload
{
    /// <summary>Gets the annual fee by category code.</summary>
    public IReadOnlyDictionary<string, decimal>? Amounts { get; init; }

    /// <summary>Gets the discount from the second member of a household.</summary>
    public decimal? FamilyDiscountPercentage { get; init; }

    /// <summary>Gets a value indicating whether to create the fund templates.</summary>
    public bool? FundTemplates { get; init; }
}
