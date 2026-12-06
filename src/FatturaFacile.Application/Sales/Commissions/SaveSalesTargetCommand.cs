// <copyright file="SaveSalesTargetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Sets the net sales expected of a representative or of a team in a period ("POST /api/v1/invoicing/sales-targets"); a
/// manager only.
/// </summary>
public sealed record SaveSalesTargetCommand : ICommand<SalesTargetDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the representative (required unless a team is given; cannot be sent with a team).
    /// </summary>
    public Optional<Guid?> SalesRepresentativeId { get; init; }

    /// <summary>
    /// Gets the team (cannot be sent with a representative).
    /// </summary>
    public Optional<Guid?> SalesTeamId { get; init; }

    /// <summary>
    /// Gets the first day of the period (required).
    /// </summary>
    public Optional<DateOnly?> PeriodStart { get; init; }

    /// <summary>
    /// Gets the last day of the period (required, not before the first one).
    /// </summary>
    public Optional<DateOnly?> PeriodEnd { get; init; }

    /// <summary>
    /// Gets the net sales expected (required, greater than zero).
    /// </summary>
    public Optional<decimal?> TargetAmount { get; init; }

    /// <summary>
    /// Gets the ISO 4217 currency code (required, three characters).
    /// </summary>
    public Optional<string?> Currency { get; init; }
}
