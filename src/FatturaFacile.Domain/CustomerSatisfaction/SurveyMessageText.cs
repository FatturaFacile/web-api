// <copyright file="SurveyMessageText.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// The invitation of a rule in one locale.
/// </summary>
public sealed class SurveyMessageText
{
    /// <summary>Gets or sets the subject.</summary>
    public string Subject { get; set; } = string.Empty;

    /// <summary>Gets or sets the body; "{customer_name}" is replaced.</summary>
    public string Body { get; set; } = string.Empty;

    /// <summary>Gets or sets the line above the one-click scores of an email.</summary>
    public string? OneClickLabel { get; set; }
}
