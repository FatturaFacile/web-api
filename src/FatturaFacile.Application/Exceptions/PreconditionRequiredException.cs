// <copyright file="PreconditionRequiredException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when the request needs a state the caller did not establish first, such as a registered mobile device (HTTP 428).
/// </summary>
public sealed class PreconditionRequiredException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="PreconditionRequiredException"/> class.
    /// </summary>
    public PreconditionRequiredException()
        : this("precondition_required", "A precondition of the request is not met.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PreconditionRequiredException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public PreconditionRequiredException(string message)
        : this("precondition_required", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PreconditionRequiredException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public PreconditionRequiredException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PreconditionRequiredException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public PreconditionRequiredException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
