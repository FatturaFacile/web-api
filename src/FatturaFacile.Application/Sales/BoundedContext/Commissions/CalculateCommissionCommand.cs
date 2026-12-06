// <copyright file="CalculateCommissionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.Commissions;

/// <summary>
/// Calculates an agent commission statement with Enasarco and FIRR ("POST /api/v1/sales-bounded-context/commissions").
/// </summary>
public sealed record CalculateCommissionCommand : ICommand<SbcCommissionStatementDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the statement number.
    /// </summary>
    public Optional<string?> StatementNumber { get; init; }

    /// <summary>
    /// Gets the agent name (required).
    /// </summary>
    public Optional<string?> AgentName { get; init; }

    /// <summary>
    /// Gets the agent jurisdiction (required).
    /// </summary>
    public Optional<string?> AgentJurisdiction { get; init; }

    /// <summary>
    /// Gets the accrual basis (required).
    /// </summary>
    public Optional<string?> AccrualBasis { get; init; }

    /// <summary>
    /// Gets the period label.
    /// </summary>
    public Optional<string?> PeriodLabel { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the commissionable base (required).
    /// </summary>
    public Optional<decimal?> CommissionableBase { get; init; }

    /// <summary>
    /// Gets the tier rules.
    /// </summary>
    public Optional<JsonElement?> TierRules { get; init; }

    /// <summary>
    /// Gets the split override percentage.
    /// </summary>
    public Optional<decimal?> SplitOverridePct { get; init; }
}
