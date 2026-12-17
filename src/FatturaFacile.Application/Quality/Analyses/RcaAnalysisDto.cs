// <copyright file="RcaAnalysisDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>A root cause analysis with its structured content.</summary>
public sealed record RcaAnalysisDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the non-conformity.</summary>
    public Guid NonconformityId { get; init; }

    /// <summary>Gets the method.</summary>
    public string Method { get; init; } = string.Empty;

    /// <summary>Gets the problem statement.</summary>
    public string ProblemStatement { get; init; } = string.Empty;

    /// <summary>Gets the root cause.</summary>
    public string? RootCause { get; init; }

    /// <summary>Gets the verification notes.</summary>
    public string? VerificationNotes { get; init; }

    /// <summary>Gets the method specific content.</summary>
    public JsonElement Content { get; init; }

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the author.</summary>
    public Guid? CreatedBy { get; init; }

    /// <summary>Gets the conclusion instant.</summary>
    public DateTime? ConcludedAt { get; init; }

    /// <summary>Gets the creation instant.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change instant.</summary>
    public DateTime? UpdatedAt { get; init; }
}
