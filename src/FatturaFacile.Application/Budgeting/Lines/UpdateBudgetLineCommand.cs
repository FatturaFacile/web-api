// <copyright file="UpdateBudgetLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Changes a line of a draft version.</summary>
public sealed record UpdateBudgetLineCommand : BudgetLineFields, ICommand<BudgetLineDto>, ITransactionalRequest
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }
}
