// <copyright file="RecruitingEmailTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>The e-mail a candidate receives when the application reaches a stage, in one locale.</summary>
public sealed record RecruitingEmailTemplateDto
{
    /// <summary>Gets the stage.</summary>
    public string Stage { get; init; } = string.Empty;

    /// <summary>Gets the locale.</summary>
    public string Locale { get; init; } = string.Empty;

    /// <summary>Gets the subject.</summary>
    public string Subject { get; init; } = string.Empty;

    /// <summary>Gets the body.</summary>
    public string Body { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the e-mail is sent.</summary>
    public bool IsEnabled { get; init; }

    /// <summary>Gets a value indicating whether the text is the default one, because the company has not written its own.</summary>
    public bool IsDefault { get; init; }
}
