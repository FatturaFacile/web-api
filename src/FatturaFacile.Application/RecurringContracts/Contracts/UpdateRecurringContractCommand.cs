// <copyright file="UpdateRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Changes the sent fields of a recurring contract; sent lines replace the stored ones.
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record UpdateRecurringContractCommand(Guid Id) : RecurringContractFields, ICommand<RecurringContractDto>, ITransactionalRequest;
