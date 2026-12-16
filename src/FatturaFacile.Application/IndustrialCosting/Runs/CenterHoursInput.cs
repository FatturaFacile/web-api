// <copyright file="CenterHoursInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The hours of a center in the period.</summary>
public sealed record CenterHoursInput
{
    /// <summary>Gets the center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the actual hours.</summary>
    public Optional<decimal?> ActualHours { get; init; }

    /// <summary>Gets the standard hours allowed.</summary>
    public Optional<decimal?> StandardHoursAllowed { get; init; }
}
