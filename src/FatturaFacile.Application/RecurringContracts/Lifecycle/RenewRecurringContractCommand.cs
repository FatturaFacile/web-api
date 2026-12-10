// <copyright file="RenewRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Renews a recurring contract by hand (Laravel "RecurringContractController::renew"): the end moves by the months of the request,
/// or by the renewal period of the contract (12 when it has none), and the contract is active again.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record RenewRecurringContractCommand(Guid Id) : ICommand<RecurringContractDto>, ITransactionalRequest
{
    /// <summary>Gets the months to add (at least 1).</summary>
    public Optional<int?> RenewalMonths { get; init; }
}
