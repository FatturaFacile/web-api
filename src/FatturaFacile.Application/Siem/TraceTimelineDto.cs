// <copyright file="TraceTimelineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Siem;

/// <summary>The errors of one trace.</summary>
public sealed record TraceTimelineDto
{
    /// <summary>Gets the trace.</summary>
    public string TraceId { get; init; } = string.Empty;

    /// <summary>Gets the components involved.</summary>
    public IReadOnlyList<string> Components { get; init; } = [];

    /// <summary>Gets the errors in order.</summary>
    public IReadOnlyList<TechnicalErrorDto> Timeline { get; init; } = [];
}
