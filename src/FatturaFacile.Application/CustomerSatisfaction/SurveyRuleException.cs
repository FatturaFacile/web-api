// <copyright file="SurveyRuleException.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// A refused customer satisfaction operation; the code is the key of the screens and the parameters are sent with it.
/// </summary>
[SuppressMessage("Roslynator", "RCS1194:Implement exception constructors", Justification = "The standard constructors are declared; the last one carries the status and the parameters.")]
public sealed class SurveyRuleException : DomainException
{
    /// <summary>Initializes a new instance of the <see cref="SurveyRuleException"/> class.</summary>
    public SurveyRuleException()
    {
        Status = 422;
    }

    /// <summary>Initializes a new instance of the <see cref="SurveyRuleException"/> class.</summary>
    /// <param name="message">The message.</param>
    public SurveyRuleException(string message)
        : base(message)
    {
        Status = 422;
    }

    /// <summary>Initializes a new instance of the <see cref="SurveyRuleException"/> class.</summary>
    /// <param name="message">The message.</param>
    /// <param name="innerException">The cause.</param>
    public SurveyRuleException(string message, Exception? innerException)
        : base(message, innerException)
    {
        Status = 422;
    }

    /// <summary>Initializes a new instance of the <see cref="SurveyRuleException"/> class.</summary>
    /// <param name="status">The HTTP status.</param>
    /// <param name="code">The code.</param>
    /// <param name="message">The English text.</param>
    /// <param name="parameters">The values of the text.</param>
    public SurveyRuleException(int status, string code, string message, IReadOnlyDictionary<string, object?>? parameters = null)
        : base(code, message, parameters)
    {
        Status = status;
    }

    /// <summary>Gets the HTTP status.</summary>
    public int Status { get; }
}
