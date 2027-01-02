// <copyright file="SaveCrmPricingRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>Creates or changes a pricing rule; absent fields stay as they are.</summary>
public sealed record SaveCrmPricingRuleCommand : ICommand<CrmPricingRuleDto>
{
    /// <summary>Gets the rule, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the kind.</summary>
    public string? RuleType { get; init; }

    /// <summary>Gets the minimum quantity.</summary>
    public decimal? MinQuantity { get; init; }

    /// <summary>Gets the partner tier.</summary>
    public Optional<string?> PartnerTierCode { get; init; }

    /// <summary>Gets the discount percentage.</summary>
    public decimal? DiscountPercent { get; init; }

    /// <summary>Gets the priority.</summary>
    public int? Priority { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the last day of validity.</summary>
    public Optional<DateOnly?> ValidTo { get; init; }

    /// <summary>Gets whether the rule applies.</summary>
    public bool? IsActive { get; init; }
}
