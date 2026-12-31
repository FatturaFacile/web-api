// <copyright file="RequestValidationException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Collections.ObjectModel;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when the input of a request is invalid (HTTP 422). <see cref="Errors"/> maps each snake_case field to its
/// localized messages, the shape of the Laravel "errors" object.
/// </summary>
public class RequestValidationException : DomainException
{
    /// <summary>
    /// The code of a validation failure.
    /// </summary>
    public const string ValidationFailed = "validation_failed";

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class.
    /// </summary>
    public RequestValidationException()
        : this("The given data was invalid.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public RequestValidationException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public RequestValidationException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public RequestValidationException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
        Errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal);
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class from field errors.
    /// </summary>
    /// <param name="errors">The messages of each field.</param>
    public RequestValidationException(IReadOnlyDictionary<string, IReadOnlyList<string>> errors)
        : base(ValidationFailed, "The given data was invalid.", parameters: null)
    {
        ArgumentNullException.ThrowIfNull(errors);
        Errors = errors;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="RequestValidationException"/> class with a stable code for one field.
    /// </summary>
    /// <param name="code">The stable machine-readable error code, which is also the translation key.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="field">The snake_case field name.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    protected RequestValidationException(string code, string message, string field, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        Errors = new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] };
    }

    /// <summary>
    /// Gets the messages of each invalid field.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> Errors { get; }

    /// <summary>
    /// Gets the translation keys of the messages of each invalid field, for the validators that name them.
    /// </summary>
    public IReadOnlyDictionary<string, IReadOnlyList<string>> MessageKeys { get; init; } = ReadOnlyDictionary<string, IReadOnlyList<string>>.Empty;

    /// <summary>
    /// Creates the exception for a single invalid field that has its own translation key.
    /// </summary>
    /// <param name="code">The translation key.</param>
    /// <param name="field">The snake_case field name.</param>
    /// <param name="message">The English message.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ForKey(string code, string field, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        return new RequestValidationException(code, message, field, parameters: null);
    }

    /// <summary>
    /// Creates the exception for a single invalid field.
    /// </summary>
    /// <param name="field">The snake_case field name.</param>
    /// <param name="message">The message.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException ForField(string field, string message)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        ArgumentException.ThrowIfNullOrWhiteSpace(message);
        return new RequestValidationException(
            new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { [field] = [message] });
    }
}
