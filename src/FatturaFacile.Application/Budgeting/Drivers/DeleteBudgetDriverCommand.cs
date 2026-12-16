// <copyright file="DeleteBudgetDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Deletes a driver of a draft version with the lines it generated.</summary>
/// <param name="Id">The driver.</param>
public sealed record DeleteBudgetDriverCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
