// <copyright file="OutboxProblemException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Outbox;

/// <summary>
/// A refusal of the event platform. Its code is the translation key of the localized message, and it carries the HTTP status.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the last one carries the status and the message key.")]
public sealed class OutboxProblemException : DomainException
{
    /// <summary>The status used when none is given.</summary>
    private const int DefaultStatus = 422;

    /// <summary>Initializes a new instance of the <see cref="OutboxProblemException"/> class.</summary>
    public OutboxProblemException()
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OutboxProblemException"/> class.</summary>
    /// <param name="message">The message.</param>
    public OutboxProblemException(string message)
        : base(message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OutboxProblemException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public OutboxProblemException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="OutboxProblemException"/> class.</summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="messageKey">The translation key, "group.key".</param>
    /// <param name="message">The English message.</param>
    /// <param name="parameters">The values substituted in the translated message.</param>
    public OutboxProblemException(int status, string messageKey, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(messageKey, message, parameters)
    {
        Status = status;
    }

    /// <summary>Gets the HTTP status.</summary>
    public int Status { get; } = DefaultStatus;
}
