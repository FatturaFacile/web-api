// <copyright file="ReplyTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>A reply template.</summary>
public sealed class ReplyTemplateDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction.</summary>
    public string Jurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the language.</summary>
    public string Locale { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the subject template.</summary>
    public string SubjectTemplate { get; set; } = string.Empty;

    /// <summary>Gets or sets the body template.</summary>
    public string BodyTemplate { get; set; } = string.Empty;

    /// <summary>Gets or sets the act categories.</summary>
    public IReadOnlyList<string> ApplicableCategories { get; set; } = [];

    /// <summary>Gets or sets the placeholders.</summary>
    public IReadOnlyList<string> Variables { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether it is offered.</summary>
    public bool IsActive { get; set; }

    /// <summary>Gets or sets a value indicating whether it is a system template.</summary>
    public bool IsSystem { get; set; }
}
