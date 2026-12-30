// <copyright file="GetTraceTimelineQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Siem;

/// <summary>Reads the errors of one trace.</summary>
/// <param name="TraceId">The trace.</param>
public sealed record GetTraceTimelineQuery(string TraceId) : IRequest<TraceTimelineDto>;
