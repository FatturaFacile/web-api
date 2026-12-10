// <copyright file="DeleteRecurringContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using MediatR;

namespace FatturaFacile.Application.RecurringContracts.Contracts;

/// <summary>
/// Deletes a recurring contract (a soft delete).
/// </summary>
/// <param name="Id">The contract.</param>
public sealed record DeleteRecurringContractCommand(Guid Id) : ICommand<Unit>, ITransactionalRequest;
