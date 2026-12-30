// <copyright file="OmniComplianceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>What may be sent to the customer of a conversation.</summary>
public sealed record OmniComplianceDto
{
    /// <summary>Gets CH, IT or INTL.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the rules applied.</summary>
    public string Strategy { get; init; } = string.Empty;

    /// <summary>Gets or initializes a value indicating whether transactional messages may leave.</summary>
    public bool UtilityAllowed { get; init; }

    /// <summary>Gets or initializes a value indicating whether marketing may leave.</summary>
    public bool MarketingAllowed { get; init; }

    /// <summary>Gets or initializes a value indicating whether the customer opted out.</summary>
    public bool OptedOut { get; init; }

    /// <summary>Gets not_applicable, registered or unregistered.</summary>
    public string AliasStatus { get; init; } = string.Empty;

    /// <summary>Gets the translation keys of the warnings.</summary>
    public IReadOnlyList<string> Warnings { get; init; } = [];

    /// <summary>Gets the consents on file.</summary>
    public IReadOnlyList<OmniConsentDto> Consents { get; init; } = [];
}
