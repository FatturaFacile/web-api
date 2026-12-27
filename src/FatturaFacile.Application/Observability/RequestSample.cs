// <copyright file="RequestSample.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Observability;

/// <summary>A finished request.</summary>
/// <param name="TenantId">The company.</param>
/// <param name="Method">The method.</param>
/// <param name="Route">The route template.</param>
/// <param name="StatusCode">The status.</param>
/// <param name="DurationMs">The duration.</param>
/// <param name="TraceId">The trace.</param>
/// <param name="CorrelationId">The correlation.</param>
public sealed record RequestSample(Guid? TenantId, string Method, string Route, int StatusCode, double DurationMs, string? TraceId, string? CorrelationId);
