// <copyright file="CreateBudgetDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Adds a driver to a draft version.</summary>
public sealed record CreateBudgetDriverCommand : BudgetDriverFields, ICommand<BudgetDriverDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }
}
