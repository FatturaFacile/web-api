// <copyright file="OmniEntityContextDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>Everything the messaging panel of a record needs.</summary>
public sealed record OmniEntityContextDto
{
    /// <summary>Gets the conversation of the record, or the latest one of its contact.</summary>
    public OmniThreadDto? Thread { get; init; }

    /// <summary>Gets the latest messages of that conversation, oldest first.</summary>
    public IReadOnlyList<OmniMessageDto> Messages { get; init; } = [];

    /// <summary>Gets the normalized number of the contact.</summary>
    public string? RecipientPhone { get; init; }

    /// <summary>Gets the name of the contact.</summary>
    public string? ContactName { get; init; }

    /// <summary>Gets or initializes a value indicating whether a PDF can be attached.</summary>
    public bool DocumentAvailable { get; init; }

    /// <summary>Gets or initializes a value indicating whether a payment link can be added.</summary>
    public bool PaymentLinkAvailable { get; init; }

    /// <summary>Gets the suggested values of the first template.</summary>
    public IReadOnlyDictionary<string, string> Variables { get; init; } = new Dictionary<string, string>(StringComparer.Ordinal);

    /// <summary>Gets the sendable templates.</summary>
    public IReadOnlyList<OmniSuggestedTemplateDto> Templates { get; init; } = [];
}
