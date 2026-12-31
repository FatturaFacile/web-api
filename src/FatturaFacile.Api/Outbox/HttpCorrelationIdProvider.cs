// <copyright file="HttpCorrelationIdProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;
using FatturaFacile.Application.Outbox;

namespace FatturaFacile.Api.Outbox;

/// <summary>
/// The correlation id of the current request (set by the correlation id middleware), else the trace id of the current
/// activity.
/// </summary>
/// <param name="accessor">The request accessor.</param>
public sealed class HttpCorrelationIdProvider(IHttpContextAccessor accessor) : ICorrelationIdProvider
{
    /// <inheritdoc/>
    public string? CorrelationId => accessor.HttpContext?.TraceIdentifier ?? Activity.Current?.TraceId.ToString();
}
