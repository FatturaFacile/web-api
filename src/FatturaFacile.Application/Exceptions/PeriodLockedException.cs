// <copyright file="PeriodLockedException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Exceptions;

/// <summary>
/// Raised when something is posted into an accounting period that does not accept it (HTTP 409, key "period.locked"). It is a
/// <see cref="RequestValidationException"/> so that the batch postings, which report refused rows, keep reporting it.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the last one carries the field.")]
public sealed class PeriodLockedException : RequestValidationException
{
    /// <summary>
    /// The error code and translation key.
    /// </summary>
    public const string PeriodLockedCode = "period.locked";

    private const string DefaultMessage = "The accounting period is locked: the posting is refused.";

    private const string DefaultField = "fiscal_period";

    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodLockedException"/> class.
    /// </summary>
    public PeriodLockedException()
        : this(DefaultMessage)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodLockedException"/> class with a message.
    /// </summary>
    /// <param name="message">The English message.</param>
    public PeriodLockedException(string message)
        : base(PeriodLockedCode, message, DefaultField, parameters: null)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodLockedException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The English message.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public PeriodLockedException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="PeriodLockedException"/> class for a field of the request.
    /// </summary>
    /// <param name="field">The snake_case field name.</param>
    /// <param name="message">The English message.</param>
    public PeriodLockedException(string field, string message)
        : base(PeriodLockedCode, message, field, parameters: null)
    {
    }
}
