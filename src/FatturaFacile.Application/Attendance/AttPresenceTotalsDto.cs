// <copyright file="AttPresenceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The head count of the presence board.</summary>
public sealed record AttPresenceTotalsDto
{
    /// <summary>Gets the employees at work.</summary>
    public int Working { get; init; }

    /// <summary>Gets the employees on a break.</summary>
    public int Break { get; init; }

    /// <summary>Gets the employees who are out.</summary>
    public int Out { get; init; }
}
