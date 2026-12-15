// <copyright file="CreateScorecardFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Adds a factor to the scorecard.</summary>
public sealed record CreateScorecardFactorCommand : ICommand<ScorecardFactorDto>, ITransactionalRequest, IScorecardFactorBody
{
    /// <inheritdoc/>
    public Optional<string?> Code { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Name { get; init; }

    /// <inheritdoc/>
    public Optional<string?> Source { get; init; }

    /// <inheritdoc/>
    public Optional<decimal?> Weight { get; init; }

    /// <inheritdoc/>
    public Optional<bool?> IsActive { get; init; }

    /// <inheritdoc/>
    public Optional<int?> SortOrder { get; init; }
}
