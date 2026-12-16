// <copyright file="CopyBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Versions;

/// <summary>Creates a draft copy of a version with its lines and drivers, as a new budget or as a forecast (default).</summary>
public sealed record CopyBudgetVersionCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the copied version.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name of the copy.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description of the copy.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the kind of the copy.</summary>
    public Optional<string?> VersionType { get; init; }
}
