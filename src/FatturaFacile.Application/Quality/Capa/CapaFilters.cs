// <copyright file="CapaFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quality.Capa;

/// <summary>The filters of the action list.</summary>
public sealed record CapaFilters
{
    /// <summary>Gets the status.</summary>
    public string? Status { get; init; }

    /// <summary>Gets the type.</summary>
    public string? Type { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public string? NonconformityId { get; init; }

    /// <summary>Gets the owner.</summary>
    public string? OwnerId { get; init; }

    /// <summary>Gets the text searched in number and title.</summary>
    public string? Search { get; init; }

    /// <summary>Gets a value indicating whether only actions past their due date are listed.</summary>
    public bool Overdue { get; init; }

    /// <summary>Gets a value indicating whether only actions waiting for the effectiveness check are listed.</summary>
    public bool PendingVerification { get; init; }

    /// <summary>Gets a value indicating whether only actions with a late effectiveness check are listed.</summary>
    public bool VerificationOverdue { get; init; }
}
