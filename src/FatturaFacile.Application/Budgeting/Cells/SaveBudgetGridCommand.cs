// <copyright file="SaveBudgetGridCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Cells;

/// <summary>Saves cells of the grid of a draft version.</summary>
public sealed record SaveBudgetGridCommand : ICommand<BudgetGridSavedDto>, ITransactionalRequest
{
    /// <summary>Gets the version.</summary>
    public Guid VersionId { get; init; }

    /// <summary>Gets the cells.</summary>
    public Optional<IReadOnlyList<BudgetGridCellFields>?> Cells { get; init; }
}
