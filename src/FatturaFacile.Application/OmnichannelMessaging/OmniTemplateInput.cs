// <copyright file="OmniTemplateInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The members of a template sent by a client. A member that is not sent keeps the stored value.</summary>
public sealed class OmniTemplateInput
{
    /// <summary>Gets the account; ignored on update.</summary>
    public Guid? AccountId { get; init; }

    /// <summary>Gets the code.</summary>
    public string? TemplateCode { get; init; }

    /// <summary>Gets the provider name of the template.</summary>
    public string? ExternalTemplateName
    {
        get;
        init => (field, HasExternalTemplateName) = (value, true);
    }

    /// <summary>Gets the category.</summary>
    public string? Category { get; init; }

    /// <summary>Gets the locale.</summary>
    public string? LocaleCode { get; init; }

    /// <summary>Gets the header media type.</summary>
    public string? HeaderMediaType { get; init; }

    /// <summary>Gets the body.</summary>
    public string? BodyText { get; init; }

    /// <summary>Gets the placeholder schema.</summary>
    public IReadOnlyList<OmniPlaceholder>? BodyPlaceholdersSchema
    {
        get;
        init => (field, HasBodyPlaceholdersSchema) = (value, true);
    }

    /// <summary>Gets the buttons.</summary>
    public IReadOnlyList<OmniButton>? InteractiveButtons
    {
        get;
        init => (field, HasInteractiveButtons) = (value, true);
    }

    /// <summary>Gets the approval status.</summary>
    public string? ApprovalStatus { get; init; }

    /// <summary>Gets whether the template is in use.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets a value indicating whether the provider name was sent.</summary>
    internal bool HasExternalTemplateName { get; private init; }

    /// <summary>Gets a value indicating whether the schema was sent.</summary>
    internal bool HasBodyPlaceholdersSchema { get; private init; }

    /// <summary>Gets a value indicating whether the buttons were sent.</summary>
    internal bool HasInteractiveButtons { get; private init; }
}
