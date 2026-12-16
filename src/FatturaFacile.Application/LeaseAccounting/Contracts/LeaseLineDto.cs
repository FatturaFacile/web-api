// <copyright file="LeaseLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaseAccounting.Contracts;

/// <summary>One month of a schedule.</summary>
public sealed record LeaseLineDto
{
    /// <summary>Gets the identifier; empty in a preview.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the version; empty in a preview.</summary>
    public Guid? ScheduleVersionId { get; init; }

    /// <summary>Gets the month number.</summary>
    public int PeriodNumber { get; init; }

    /// <summary>Gets the first day.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the opening liability.</summary>
    public string OpeningLiability { get; init; } = "0.00";

    /// <summary>Gets the payment.</summary>
    public string Payment { get; init; } = "0.00";

    /// <summary>Gets the interest.</summary>
    public string Interest { get; init; } = "0.00";

    /// <summary>Gets the principal.</summary>
    public string Principal { get; init; } = "0.00";

    /// <summary>Gets the closing liability.</summary>
    public string ClosingLiability { get; init; } = "0.00";

    /// <summary>Gets the opening asset.</summary>
    public string RouOpening { get; init; } = "0.00";

    /// <summary>Gets the depreciation.</summary>
    public string Depreciation { get; init; } = "0.00";

    /// <summary>Gets the closing asset.</summary>
    public string RouClosing { get; init; } = "0.00";

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;
}
