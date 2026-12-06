// <copyright file="EntityNotFoundException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// Raised when a requested entity does not exist or is not visible in the current scope (HTTP 404).
/// </summary>
public sealed class EntityNotFoundException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class.
    /// </summary>
    public EntityNotFoundException()
        : this("The requested resource was not found.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public EntityNotFoundException(string message)
        : this(message, innerException: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public EntityNotFoundException(string message, Exception? innerException)
        : base(message, innerException)
    {
        EntityName = string.Empty;
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="EntityNotFoundException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable error code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public EntityNotFoundException(string code, string message, IReadOnlyDictionary<string, object?>? parameters)
        : base(code, message, parameters)
    {
        EntityName = string.Empty;
    }

    private EntityNotFoundException(string entityName, object key, string message)
        : base(
            "not_found",
            message,
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["entity"] = entityName, ["key"] = key })
    {
        EntityName = entityName;
        Key = key;
    }

    /// <summary>
    /// Gets the entity (resource) name.
    /// </summary>
    public string EntityName { get; }

    /// <summary>
    /// Gets the key that was looked up, when known.
    /// </summary>
    public object? Key { get; }

    /// <summary>
    /// Creates the exception for an entity and the key that was looked up.
    /// </summary>
    /// <param name="entityName">The entity (resource) name.</param>
    /// <param name="key">The key that was looked up.</param>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException For(string entityName, object key)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(entityName);
        ArgumentNullException.ThrowIfNull(key);
        return new EntityNotFoundException(entityName, key, $"{entityName} '{key}' was not found.");
    }
}
