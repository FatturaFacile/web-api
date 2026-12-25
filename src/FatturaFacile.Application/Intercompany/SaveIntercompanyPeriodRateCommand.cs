// <copyright file="SaveIntercompanyPeriodRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// Fixes a rate of a period end, replacing the one already there.
/// </summary>
/// <param name="GroupId">The group.</param>
public sealed record SaveIntercompanyPeriodRateCommand(Guid GroupId) : IRequest<IntercompanyPeriodRateDto>
{
    /// <summary>Gets the converted currency.</summary>
    public string? Currency { get; init; }

    /// <summary>Gets the rate type.</summary>
    public string? RateType { get; init; }

    /// <summary>Gets the period end.</summary>
    public DateOnly? PeriodEnd { get; init; }

    /// <summary>Gets the rate.</summary>
    public decimal? Rate { get; init; }

    /// <summary>Gets the note.</summary>
    public string? Note { get; init; }
}
