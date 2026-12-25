// <copyright file="GroupFirstConsolidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>The figures of the first consolidation of an entity, in the presentation currency.</summary>
public sealed record GroupFirstConsolidation
{
    /// <summary>Gets a value indicating whether acquisition data is given.</summary>
    public bool HasAcquisition { get; init; }

    /// <summary>Gets the book equity acquired.</summary>
    public decimal BookEquity { get; init; }

    /// <summary>Gets the fair value step-up.</summary>
    public decimal StepUp { get; init; }

    /// <summary>Gets the deferred tax liability of the step-up.</summary>
    public decimal Dtl { get; init; }

    /// <summary>Gets the equity at fair value.</summary>
    public decimal FairValueEquity { get; init; }

    /// <summary>Gets the cost attributed to the group.</summary>
    public decimal Cost { get; init; }

    /// <summary>Gets the share of third parties at acquisition.</summary>
    public decimal NciAtAcquisition { get; init; }

    /// <summary>Gets the difference of a consolidated entity.</summary>
    public decimal Difference { get; init; }

    /// <summary>Gets the difference of an entity carried at equity.</summary>
    public decimal EquityMethodDifference { get; init; }
}
