// <copyright file="SaveCrmQuoteConfigurationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Cpq;

/// <summary>
/// Creates or changes a quote; absent fields stay as they are. The discounts, the total and the approver are always
/// computed by the server.
/// </summary>
public sealed record SaveCrmQuoteConfigurationCommand : ICommand<CrmQuoteConfigurationDto>
{
    /// <summary>Gets the quote, or null to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the opportunity.</summary>
    public Guid? OpportunityId { get; init; }

    /// <summary>Gets the product configuration.</summary>
    public Guid? ProductConfigurationId { get; init; }

    /// <summary>Gets the partner.</summary>
    public Guid? PartnerId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the unit price.</summary>
    public decimal? UnitPrice { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the added discount.</summary>
    public decimal? ExtraDiscountPercent { get; init; }
}
