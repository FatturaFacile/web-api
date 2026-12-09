// <copyright file="AdventureParksRuleException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Domain.AdventureParks;

/// <summary>
/// A refused business rule of the adventure parks (HTTP 422). The code is a stable identifier for the clients and the
/// parameters are returned as the machine readable context of the refusal.
/// </summary>
public sealed class AdventureParksRuleException : DomainException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="AdventureParksRuleException"/> class.
    /// </summary>
    public AdventureParksRuleException()
        : this("refused", "The operation was refused.")
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AdventureParksRuleException"/> class with a message.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    public AdventureParksRuleException(string message)
        : this("refused", message)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AdventureParksRuleException"/> class with a message and an inner exception.
    /// </summary>
    /// <param name="message">The message that describes the error.</param>
    /// <param name="innerException">The exception that caused this one.</param>
    public AdventureParksRuleException(string message, Exception? innerException)
        : base(message, innerException)
    {
    }

    /// <summary>
    /// Initializes a new instance of the <see cref="AdventureParksRuleException"/> class with a code and context.
    /// </summary>
    /// <param name="code">The stable machine-readable rule code.</param>
    /// <param name="message">The English message that describes the error.</param>
    /// <param name="context">The context of the refusal, also substituted in the translated message.</param>
    public AdventureParksRuleException(string code, string message, IReadOnlyDictionary<string, object?>? context = null)
        : base(code, message, context)
    {
    }
}
