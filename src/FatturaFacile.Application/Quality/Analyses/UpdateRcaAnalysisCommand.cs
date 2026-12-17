// <copyright file="UpdateRcaAnalysisCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Quality.Analyses;

/// <summary>Changes the sent fields of an analysis.</summary>
public sealed record UpdateRcaAnalysisCommand : RcaAnalysisFields, ICommand<RcaAnalysisDto>, ITransactionalRequest
{
    /// <summary>Gets the analysis.</summary>
    public Guid Id { get; init; }
}
