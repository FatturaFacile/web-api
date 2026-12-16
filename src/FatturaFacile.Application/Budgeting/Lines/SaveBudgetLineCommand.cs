// <copyright file="SaveBudgetLineCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Lines;

/// <summary>Saves the amount of a combination in a period; saving it again replaces the line.</summary>
public sealed record SaveBudgetLineCommand : BudgetLineFields, ICommand<BudgetLineDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }
}
