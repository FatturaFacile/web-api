// <copyright file="NonconformityFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Nonconformities;

/// <summary>The filters of the non-conformity list, as sent in the query string.</summary>
public sealed record NonconformityFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the source.</summary>
    public string? Source { get; init; }

    /// <summary>Gets the severity.</summary>
    public string? Severity { get; init; }

    /// <summary>Gets the priority.</summary>
    public string? Priority { get; init; }

    /// <summary>Gets the owner.</summary>
    public string? OwnerId { get; init; }

    /// <summary>Gets the first detection day.</summary>
    public string? From { get; init; }

    /// <summary>Gets the last detection day.</summary>
    public string? To { get; init; }

    /// <summary>Gets the text searched in number, title and lot.</summary>
    public string? Search { get; init; }

    /// <summary>Gets a value indicating whether only the overdue ones are listed.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets a value indicating whether only the open ones are listed.</summary>
    public bool Open { get; init; }
}
