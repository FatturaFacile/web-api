// <copyright file="ConcludeRcaAnalysisCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Concludes an analysis with its root cause.</summary>
public sealed record ConcludeRcaAnalysisCommand : ICommand<RcaAnalysisDto>, ITransactionalRequest
{
    /// <summary>Gets the analysis.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the root cause, when it is not the stored one.</summary>
    public Optional<string?> RootCause { get; init; }
}
