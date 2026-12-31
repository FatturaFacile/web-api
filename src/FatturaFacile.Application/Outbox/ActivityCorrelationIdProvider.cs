// <copyright file="ActivityCorrelationIdProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics;

namespace FatturaFacile.Application.Outbox;

/// <summary>The default <see cref="ICorrelationIdProvider"/>: the trace id of the current activity.</summary>
public sealed class ActivityCorrelationIdProvider : ICorrelationIdProvider
{
    /// <inheritdoc/>
    public string? CorrelationId => Activity.Current?.TraceId.ToString();
}
