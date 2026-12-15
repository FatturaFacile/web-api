// <copyright file="UpdateScorecardFactorCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>Changes a scorecard factor; only the fields that are sent change.</summary>
public sealed record UpdateScorecardFactorCommand : ICommand<ScorecardFactorDto>, ITransactionalRequest, IScorecardFactorBody
{
    /// <summary>Gets the factor.</summary>
    public Guid Id { get; init; }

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
