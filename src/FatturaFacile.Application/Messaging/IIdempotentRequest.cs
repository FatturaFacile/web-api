// <copyright file="IIdempotentRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Messaging;

/// <summary>
/// Marks a request that can be de-duplicated in process by an idempotency key (for hosts without HTTP, such as the
/// WPF client). Over HTTP the "Idempotency-Key" header is handled by the Web API middleware instead, so HTTP callers
/// leave <see cref="IdempotencyKey"/> empty.
/// </summary>
public interface IIdempotentRequest
{
    /// <summary>
    /// Gets the idempotency key, or <see langword="null"/> to run the request without de-duplication.
    /// </summary>
    public string? IdempotencyKey { get; }
}
