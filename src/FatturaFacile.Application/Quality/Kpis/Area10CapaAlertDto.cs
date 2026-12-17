// <copyright file="Area10CapaAlertDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>An overdue action.</summary>
public sealed record Area10CapaAlertDto
{
    /// <summary>Gets the action.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the title.</summary>
    public string Description { get; init; } = string.Empty;

    /// <summary>Gets the due date.</summary>
    public DateOnly DueDate { get; init; }
}
