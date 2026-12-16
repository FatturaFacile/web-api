// <copyright file="UpdateBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Changes a draft version.</summary>
public sealed record UpdateBudgetVersionCommand : BudgetVersionFields, ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid Id { get; init; }
}
