// <copyright file="TooManyRequestsException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when an operation was repeated more often than allowed (HTTP 429 with a "Retry-After" header).
/// </summary>
/// <param name="code">The stable machine-readable error code.</param>
/// <param name="message">The English message that describes the error.</param>
/// <param name="retryAfterSeconds">The number of seconds a client should wait before retrying.</param>
public sealed class TooManyRequestsException(string code, string message, int retryAfterSeconds)
    : DomainException(code, message, parameters: null)
{
    /// <summary>
    /// Gets the number of seconds a client should wait before retrying.
    /// </summary>
    public int RetryAfterSeconds { get; } = retryAfterSeconds;
}
