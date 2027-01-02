// <copyright file="SubmitCrmDealRegistrationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Partners;

/// <summary>Registers a customer deal of a partner.</summary>
public sealed record SubmitCrmDealRegistrationCommand : ICommand<CrmDealRegistrationDto>
{
    /// <summary>Gets the partner.</summary>
    public Guid? PartnerId { get; init; }

    /// <summary>Gets the customer.</summary>
    public string? CustomerName { get; init; }

    /// <summary>Gets the opportunity.</summary>
    public Guid? OpportunityId { get; init; }

    /// <summary>Gets the expected amount.</summary>
    public decimal? ExpectedAmount { get; init; }

    /// <summary>Gets the currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the registration day.</summary>
    public DateOnly? RegisteredOn { get; init; }

    /// <summary>Gets the last protected day.</summary>
    public DateOnly? ExpiresOn { get; init; }
}
