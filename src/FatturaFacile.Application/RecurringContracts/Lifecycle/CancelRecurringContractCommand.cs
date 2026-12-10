// <copyright file="CancelRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Cancels a recurring contract (Laravel "RecurringContractController::cancel"), keeping why and when.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record CancelRecurringContractCommand(Guid Id) : ICommand<RecurringContractDto>, ITransactionalRequest
{
    /// <summary>Gets the reason (at most 500 characters).</summary>
    public Optional<string?> CancellationReason { get; init; }
}
