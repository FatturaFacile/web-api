// <copyright file="GetUnpaidDashboardQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CollectionRemittances.Unpaids;

/// <summary>Gets the unpaid figures and returns.</summary>
public sealed record GetUnpaidDashboardQuery : IQuery<UnpaidDashboardDto>
{
    /// <summary>Gets the first return day (yyyy-MM-dd).</summary>
    public string? From { get; init; }

    /// <summary>Gets the last return day (yyyy-MM-dd).</summary>
    public string? To { get; init; }

    /// <summary>Gets the customer.</summary>
    public string? CustomerId { get; init; }

    /// <summary>Gets the ISO reason.</summary>
    public string? ReasonCode { get; init; }

    /// <summary>Gets the kind of return.</summary>
    public string? ReturnType { get; init; }

    /// <summary>Gets the page.</summary>
    public string? Page { get; init; }

    /// <summary>Gets the page size, 100 at most.</summary>
    public string? PerPage { get; init; }
}
