// <copyright file="CreateRcaAnalysisCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Opens an analysis on a non-conformity.</summary>
public sealed record CreateRcaAnalysisCommand : RcaAnalysisFields, ICommand<RcaAnalysisDto>, ITransactionalRequest
{
    /// <summary>Gets the non-conformity.</summary>
    public Guid NonconformityId { get; init; }

    /// <summary>Gets the method.</summary>
    public Optional<string?> Method { get; init; }
}
