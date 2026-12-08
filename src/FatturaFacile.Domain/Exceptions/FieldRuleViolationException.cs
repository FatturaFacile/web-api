// <copyright file="FieldRuleViolationException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Domain.Exceptions;

/// <summary>
/// A business rule broken by one field of the request: a 422 that carries a code and names the field.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the fourth one names the field.")]
public sealed class FieldRuleViolationException : DomainException
{
    /// <summary>Initializes a new instance of the <see cref="FieldRuleViolationException"/> class.</summary>
    public FieldRuleViolationException()
        : this("business_rule_violation", "request", "A business rule was violated.")
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FieldRuleViolationException"/> class.</summary>
    /// <param name="message">The message.</param>
    public FieldRuleViolationException(string message)
        : this("business_rule_violation", "request", message)
    {
    }

    /// <summary>Initializes a new instance of the <see cref="FieldRuleViolationException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public FieldRuleViolationException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Field = "request";
    }

    /// <summary>Initializes a new instance of the <see cref="FieldRuleViolationException"/> class.</summary>
    /// <param name="code">The stable code.</param>
    /// <param name="field">The field that breaks the rule.</param>
    /// <param name="message">The message.</param>
    /// <param name="parameters">The values of the message.</param>
    public FieldRuleViolationException(string code, string field, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(field);
        Field = field;
    }

    /// <summary>Gets the field that breaks the rule.</summary>
    public string Field { get; }
}
