// <copyright file="RollForwardBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Moves an approved rolling forecast to a window that starts later.</summary>
public sealed record RollForwardBudgetVersionCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the rolling forecast.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets how many months the window moves.</summary>
    public Optional<int?> ShiftMonths { get; init; }

    /// <summary>Gets the percentage applied to the months ahead.</summary>
    public Optional<decimal?> AdjustmentPercent { get; init; }
}
