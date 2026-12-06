// <copyright file="DomainException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// Base class of the exceptions raised by domain and application rules. Each subclass maps to one HTTP status in the
/// Web API host and carries a stable machine-readable <see cref="Code"/> plus optional translation parameters.
/// </summary>
public abstract class DomainException : Exception
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class.
    /// </summary>
    protected DomainException()
        : this("A domain rule was violated.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    protected DomainException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    protected DomainException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Code = "domain_error";
        Parameters = new Dictionary<string, object?>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="DomainException"/> class with a code and translation parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code (also used as translation key suffix).</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    protected DomainException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(code);
        Code = code;
        Parameters = parameters ?? new Dictionary<string, object?>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Gets the stable machine-readable error code.
    /// </summary>
    public string Code { get; }

    /// <summary>
    /// Gets the values substituted in the translated message.
    /// </summary>
    public IReadOnlyDictionary<string, object?> Parameters { get; }
}
