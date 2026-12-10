// <copyright file="RunBillingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Billing;

/// <summary>
/// Executes a manual billing run (Laravel "RecurringBillingRunController::store"): every contract that is due, or only the ones
/// listed, is invoiced.
/// </summary>
public sealed record RunBillingCommand : ICommand<BillingRunDto>, ITransactionalRequest
{
    /// <summary>Gets the day up to which contracts are due (today when absent).</summary>
    public Optional<DateOnly?> CutoffDate { get; init; }

    /// <summary>Gets the contracts to bill (UUIDs; every contract that is due when absent).</summary>
    public Optional<IReadOnlyList<string>?> ContractIds { get; init; }
}
