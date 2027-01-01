// <copyright file="GetCrmCustomerTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Crm.Customers;

/// <summary>Lists what happened with a customer, newest first.</summary>
public sealed record GetCrmCustomerTimelineQuery : IQuery<IReadOnlyList<CrmTimelineEventDto>>
{
    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the kinds wanted, all when empty.</summary>
    public IReadOnlyList<string> Types { get; init; } = [];

    /// <summary>Gets the first day.</summary>
    public DateOnly? From { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly? To { get; init; }

    /// <summary>Gets the most events, 50 by default.</summary>
    public int? Limit { get; init; }
}
