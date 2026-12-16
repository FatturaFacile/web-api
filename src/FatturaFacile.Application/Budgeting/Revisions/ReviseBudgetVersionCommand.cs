// <copyright file="ReviseBudgetVersionCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Budgeting.Versions;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Budgeting.Revisions;

/// <summary>Creates a draft revision of an approved budget.</summary>
public sealed record ReviseBudgetVersionCommand : ICommand<BudgetVersionDto>, ITransactionalRequest
{
    /// <summary>Gets the approved budget.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description.</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets why.</summary>
    public Optional<string?> Reason { get; init; }

    /// <summary>Gets the translated suffix of the default name, with a ":number" placeholder.</summary>
    public string NameSuffix { get; init; } = "Revision :number";
}
