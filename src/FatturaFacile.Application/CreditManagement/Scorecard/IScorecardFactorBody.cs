// <copyright file="IScorecardFactorBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.CreditManagement.Scorecard;

/// <summary>The fields of a scorecard factor.</summary>
public interface IScorecardFactorBody
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the source of the sub-score.</summary>
    public Optional<string?> Source { get; }

    /// <summary>Gets the relative weight.</summary>
    public Optional<decimal?> Weight { get; }

    /// <summary>Gets a value indicating whether the factor takes part in the scoring.</summary>
    public Optional<bool?> IsActive { get; }

    /// <summary>Gets the calculation order.</summary>
    public Optional<int?> SortOrder { get; }
}
