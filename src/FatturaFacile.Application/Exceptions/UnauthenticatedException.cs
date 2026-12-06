// <copyright file="UnauthenticatedException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when an operation needs an authenticated caller and there is none, or the session expired (HTTP 401).
/// </summary>
public sealed class UnauthenticatedException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthenticatedException"/> class.
    /// </summary>
    public UnauthenticatedException()
        : this("unauthenticated", "Unauthenticated.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthenticatedException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public UnauthenticatedException(string message)
        : this("unauthenticated", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthenticatedException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public UnauthenticatedException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UnauthenticatedException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public UnauthenticatedException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
