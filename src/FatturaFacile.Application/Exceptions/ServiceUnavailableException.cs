// <copyright file="ServiceUnavailableException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when the target is temporarily unavailable, such as a tenant in maintenance receiving a write (HTTP 503 with
/// a "Retry-After" header).
/// </summary>
public sealed class ServiceUnavailableException : DomainException
{
    /// <summary>
    /// The default number of seconds a client should wait before retrying.
    /// </summary>
    public const int DefaultRetryAfterSeconds = 60;

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class.
    /// </summary>
    public ServiceUnavailableException()
        : this("service_unavailable", "The service is temporarily unavailable.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ServiceUnavailableException(string message)
        : this("service_unavailable", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ServiceUnavailableException(string message, Exception? innerException)
        : base(message, innerException)
    {
        RetryAfterSeconds = DefaultRetryAfterSeconds;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ServiceUnavailableException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public ServiceUnavailableException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
        RetryAfterSeconds = DefaultRetryAfterSeconds;
    }

    /// <summary>
    /// Gets or initializes the number of seconds a client should wait before retrying.
    /// </summary>
    public int RetryAfterSeconds { get; init; }
}
