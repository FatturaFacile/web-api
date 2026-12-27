// <copyright file="OmniTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A message template.</summary>
public sealed record OmniTemplateDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the account.</summary>
    public Guid AccountId { get; init; }

    /// <summary>Gets the channel type of the account; null when the account was removed.</summary>
    public string? ChannelType { get; init; }

    /// <summary>Gets the code.</summary>
    public string TemplateCode { get; init; } = string.Empty;

    /// <summary>Gets the provider name of the template.</summary>
    public string? ExternalTemplateName { get; init; }

    /// <summary>Gets the category.</summary>
    public string Category { get; init; } = string.Empty;

    /// <summary>Gets the locale.</summary>
    public string LocaleCode { get; init; } = string.Empty;

    /// <summary>Gets the header media type.</summary>
    public string HeaderMediaType { get; init; } = string.Empty;

    /// <summary>Gets the body.</summary>
    public string BodyText { get; init; } = string.Empty;

    /// <summary>Gets the placeholder schema.</summary>
    public IReadOnlyList<OmniPlaceholder> BodyPlaceholdersSchema { get; init; } = [];

    /// <summary>Gets the buttons.</summary>
    public IReadOnlyList<OmniButton> InteractiveButtons { get; init; } = [];

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the template is in use.</summary>
    public bool IsActive { get; init; }
}
