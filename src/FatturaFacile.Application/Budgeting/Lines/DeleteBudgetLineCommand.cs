// <copyright file="DeleteBudgetLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Deletes a line of a draft version.</summary>
/// <param name="Id">The line.</param>
public sealed record DeleteBudgetLineCommand(Guid Id) : ICommand<bool>, ITransactionalRequest;
