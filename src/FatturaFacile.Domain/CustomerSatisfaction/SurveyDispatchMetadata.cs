// <copyright file="SurveyDispatchMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CustomerSatisfaction;

/// <summary>
/// Why and how an invitation was decided.
/// </summary>
public sealed class SurveyDispatchMetadata
{
    /// <summary>Gets or sets the dimensions.</summary>
    public SurveyDispatchDimensions Dimensions { get; set; } = new();

    /// <summary>Gets or sets the cooldown of the rule at decision time.</summary>
    public int CooldownDays { get; set; }

    /// <summary>Gets or sets when the rules were evaluated.</summary>
    public DateTime EvaluatedAt { get; set; }

    /// <summary>Gets or sets why the provider refused the message.</summary>
    public string? Error { get; set; }
}
