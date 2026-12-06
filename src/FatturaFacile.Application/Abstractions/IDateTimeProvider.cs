// <copyright file="IDateTimeProvider.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Abstractions;

/// <summary>
/// Source of the current time, replaceable in tests. The default implementation delegates to
/// <see cref="TimeProvider"/>; this narrow contract keeps the Application layer API stable for the WPF client.
/// </summary>
[SuppressMessage("Design", "MA0188:Use System.TimeProvider instead of defining a custom time abstraction", Justification = "Contract required by the architecture; the implementation is backed by System.TimeProvider.")]
public interface IDateTimeProvider
{
    /// <summary>
    /// Gets the current instant in UTC ("DateTimeKind.Utc").
    /// </summary>
    public DateTime UtcNow { get; }
}
