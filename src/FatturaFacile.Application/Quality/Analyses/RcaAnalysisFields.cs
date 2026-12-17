// <copyright file="RcaAnalysisFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>The writable fields of a root cause analysis.</summary>
public abstract record RcaAnalysisFields
{
    /// <summary>Gets the problem statement.</summary>
    public Optional<string?> ProblemStatement { get; init; }

    /// <summary>Gets the root cause.</summary>
    public Optional<string?> RootCause { get; init; }

    /// <summary>Gets the verification notes.</summary>
    public Optional<string?> VerificationNotes { get; init; }

    /// <summary>Gets the method specific content.</summary>
    public Optional<JsonElement?> Content { get; init; }
}
