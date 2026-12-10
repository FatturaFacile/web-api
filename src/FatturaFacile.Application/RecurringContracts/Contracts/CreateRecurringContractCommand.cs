// <copyright file="CreateRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Creates a recurring contract with its lines and its optional indexation clause.
/// </summary>
public sealed record CreateRecurringContractCommand : RecurringContractFields, ICommand<RecurringContractDto>, ITransactionalRequest;
