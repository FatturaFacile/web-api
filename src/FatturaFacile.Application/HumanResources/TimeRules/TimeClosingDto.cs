// <copyright file="TimeClosingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The closing of a month of working time.</summary>
public sealed record TimeClosingDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the status, closed or reopened.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the instant of the closing.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets who closed the month.</summary>
    public Guid? ClosedBy { get; init; }

    /// <summary>Gets the instant of the last reopening.</summary>
    public DateTime? ReopenedAt { get; init; }

    /// <summary>Gets who reopened the month.</summary>
    public Guid? ReopenedBy { get; init; }

    /// <summary>Gets why the month was reopened.</summary>
    public string? ReopenReason { get; init; }

    /// <summary>Gets how many times the month was reopened.</summary>
    public int ReopenCount { get; init; }

    /// <summary>Gets the totals at the closing.</summary>
    public JsonElement? Summary { get; init; }
}
