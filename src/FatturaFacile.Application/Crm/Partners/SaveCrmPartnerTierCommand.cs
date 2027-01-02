// <copyright file="SaveCrmPartnerTierCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Creates or changes a partner tier.</summary>
public sealed record SaveCrmPartnerTierCommand : ICommand<CrmPartnerTierDto>
{
    /// <summary>Gets the tier, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string? Code { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the rank.</summary>
    public int? Rank { get; init; }

    /// <summary>Gets the revenue needed.</summary>
    public decimal? MinAnnualRevenue { get; init; }

    /// <summary>Gets the discount.</summary>
    public decimal? DiscountPercent { get; init; }

    /// <summary>Gets the funds accrued.</summary>
    public decimal? MdfPercent { get; init; }
}
