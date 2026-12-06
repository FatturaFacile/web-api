// <copyright file="UniqueConstraintViolationException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// Raised by the unit of work when a save violates a unique index or a primary key: another request stored the same
/// record first (HTTP 409). The unit of work discards the pending changes before it raises it, so a handler can read the
/// winning record and continue.
/// </summary>
public sealed class UniqueConstraintViolationException : DomainException
{
    /// <summary>
    /// The code of the problem.
    /// </summary>
    public const string ProblemCode = "unique_constraint_violation";

    /// <summary>
    /// Initializes a new instance of the <see cref="UniqueConstraintViolationException"/> class.
    /// </summary>
    public UniqueConstraintViolationException()
        : this("The record already exists.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UniqueConstraintViolationException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public UniqueConstraintViolationException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UniqueConstraintViolationException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception of the data store.</param>
    public UniqueConstraintViolationException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="UniqueConstraintViolationException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable code of the problem.</param>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="parameters">The values the translated message uses, or <see langword="null"/>.</param>
    public UniqueConstraintViolationException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
    }
}
