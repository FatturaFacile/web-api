// <copyright file="ConflictException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// Raised when the request conflicts with the current state of the resource, such as a duplicate key or a
/// concurrent request still in progress (HTTP 409).
/// </summary>
public sealed class ConflictException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class.
    /// </summary>
    public ConflictException()
        : this("The request conflicts with the current state of the resource.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ConflictException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ConflictException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ConflictException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public ConflictException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
