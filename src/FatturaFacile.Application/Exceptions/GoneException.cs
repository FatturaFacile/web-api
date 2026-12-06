// <copyright file="GoneException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when a one-time link (e-mail verification, password reset) is valid no more (HTTP 410).
/// </summary>
public sealed class GoneException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GoneException"/> class.
    /// </summary>
    public GoneException()
        : this("gone", "The resource is no longer available.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoneException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public GoneException(string message)
        : this("gone", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoneException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public GoneException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="GoneException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public GoneException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
