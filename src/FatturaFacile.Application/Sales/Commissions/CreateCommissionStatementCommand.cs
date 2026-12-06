// <copyright file="CreateCommissionStatementCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// Gathers the accrued commissions of a representative for a period into a draft statement ("POST
/// /api/v1/invoicing/commission-statements"); a manager only.
/// </summary>
public sealed record CreateCommissionStatementCommand : ICommand<CommissionStatementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the representative the statement is for. Leaving it out is accepted by the validation and answered with 404, as
    /// Laravel "findOrFail(null)" does.
    /// </summary>
    public Optional<Guid?> SalesRepresentativeId { get; init; }

    /// <summary>
    /// Gets the first day of the period (required).
    /// </summary>
    public Optional<DateOnly?> From { get; init; }

    /// <summary>
    /// Gets the last day of the period (required, not before the first one).
    /// </summary>
    public Optional<DateOnly?> To { get; init; }
}
