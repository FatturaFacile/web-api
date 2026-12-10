// <copyright file="ActivateRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Contracts;

namespace FatturaFacile.Application.RecurringContracts.Lifecycle;

/// <summary>
/// Activates a recurring contract (Laravel "RecurringContractController::activate"): it is billed from now on.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record ActivateRecurringContractCommand(Guid Id) : ICommand<RecurringContractDto>, ITransactionalRequest;
