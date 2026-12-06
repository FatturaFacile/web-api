// <copyright file="IdempotencyDefaults.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Behaviors;

/// <summary>
/// Limits of the idempotency keys, shared by the MediatR behavior and the HTTP middleware.
/// </summary>
public static class IdempotencyDefaults
{
    /// <summary>
    /// The maximum length of a key.
    /// </summary>
    public const int MaxKeyLength = 255;

    /// <summary>
    /// The maximum size of a stored response body, in bytes (1 MiB).
    /// </summary>
    public const int MaxStoredBytes = 1_048_576;

    /// <summary>
    /// Gets the lifetime of a stored response.
    /// </summary>
    public static TimeSpan Lifetime { get; } = TimeSpan.FromHours(24);
}
