// <copyright file="AccrueCommissionsCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Creates a commission for each issued invoice of a period that carries an agent, once ("POST
/// /api/v1/invoicing/commissions/accrue"); a manager only.
/// </summary>
public sealed record AccrueCommissionsCommand : ICommand<CommissionAccrualDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the first day of the period (required).
    /// </summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>
    /// Gets the last day of the period (required, not before the first one).
    /// </summary>
    public Optional<DateOnly?> To { get; init; }
}
