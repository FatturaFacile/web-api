// <copyright file="CreateBudgetScenarioCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Creates a draft scenario from any version with every amount scaled.</summary>
public sealed record CreateBudgetScenarioCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the base version.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of scenario.</summary>
    public Optional<string?> ScenarioKind { get; init; }

    /// <summary>Gets the percentage applied to the amounts.</summary>
    public Optional<decimal?> AdjustmentPercent { get; init; }
}
