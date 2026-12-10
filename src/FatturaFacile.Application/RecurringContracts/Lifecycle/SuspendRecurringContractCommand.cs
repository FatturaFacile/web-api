// <copyright file="SuspendRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Suspends a recurring contract (Laravel "RecurringContractController::suspend"): it is not billed until it is activated again.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record SuspendRecurringContractCommand(Guid Id) : ICommand<RecurringContractDto>, ITransactionalRequest;
