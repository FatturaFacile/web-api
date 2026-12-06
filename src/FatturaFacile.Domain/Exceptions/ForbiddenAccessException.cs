// <copyright file="ForbiddenAccessException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// Raised when the caller is authenticated but not allowed to perform the action (HTTP 403). The <see cref="DomainException.Code"/>
/// distinguishes the reason, for example "permission_denied", "company_access_revoked" or "tenant_suspended".
/// </summary>
public sealed class ForbiddenAccessException : DomainException
{
    /// <summary>
    /// The default code: the role or permissions of the caller do not allow the action.
    /// </summary>
    public const string PermissionDenied = "permission_denied";

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class.
    /// </summary>
    public ForbiddenAccessException()
        : this(PermissionDenied, "This action is unauthorized.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public ForbiddenAccessException(string message)
        : this(PermissionDenied, message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public ForbiddenAccessException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="ForbiddenAccessException"/> class with a code and parameters.
    /// </summary>
    /// <param name="code">The stable machine-readable reason code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="parameters">The values substituted in the translated message, if any.</param>
    public ForbiddenAccessException(string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
    }
}
