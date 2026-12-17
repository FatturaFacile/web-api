// <copyright file="EightDHeaderFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.QualityMaintenance.EightD;

/// <summary>The header of an 8D report.</summary>
public abstract record EightDHeaderFields
{
    /// <summary>Gets the title.</summary>
    public Optional<string?> Title { get; init; }

    /// <summary>Gets the kind.</summary>
    public Optional<string?> Kind { get; init; }

    /// <summary>Gets the team leader.</summary>
    public Optional<Guid?> LeaderId { get; init; }

    /// <summary>Gets the target date.</summary>
    public Optional<DateOnly?> TargetDate { get; init; }
}
