// <copyright file="ApplyContractIndexationCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;

namespace FatturaFacile.Application.RecurringContracts.Indexation;

/// <summary>
/// Applies a published price index rate to a recurring contract (Laravel "RecurringContractController::applyIndexation").
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record ApplyContractIndexationCommand(Guid Id) : ICommand<IndexationLogDto>, ITransactionalRequest
{
    /// <summary>Gets the published rate to apply.</summary>
    public Optional<Guid?> PriceIndexRateId { get; init; }
}
