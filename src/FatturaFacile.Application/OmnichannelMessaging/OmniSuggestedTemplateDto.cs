// <copyright file="OmniSuggestedTemplateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>A sendable template with the values the record already provides.</summary>
public sealed record OmniSuggestedTemplateDto : OmniTemplateDto
{
    /// <summary>Initializes a new instance of the <see cref="OmniSuggestedTemplateDto"/> class.</summary>
    /// <param name="template">The template.</param>
    /// <param name="suggested">The values by placeholder number.</param>
    public OmniSuggestedTemplateDto(OmniTemplateDto template, IReadOnlyDictionary<string, string> suggested)
        : base(template)
    {
        SuggestedVariables = suggested;
    }

    /// <summary>Gets the values by placeholder number.</summary>
    public IReadOnlyDictionary<string, string> SuggestedVariables { get; }
}
