// <copyright file="UpdateBudgetDriverCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Drivers;

/// <summary>Changes a driver of a draft version.</summary>
public sealed record UpdateBudgetDriverCommand : BudgetDriverFields, ICommand<BudgetDriverDto>, ITransactionalRequest
{
    /// <summary>Gets the driver.</summary>
    public Guid Id { get; init; }
}
