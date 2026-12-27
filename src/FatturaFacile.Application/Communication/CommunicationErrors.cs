// <copyright file="CommunicationErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Communication;

/// <summary>The refusals of the communication endpoints.</summary>
public static class CommunicationErrors
{
    /// <summary>The template does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TemplateNotFound() => new("communication_template_not_found", "Template not found.", parameters: null);

    /// <summary>No active template serves the code and channel.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException NoActiveTemplate() => new("communication_no_active_template", "No active template for this code and channel.", parameters: null);

    /// <summary>The preview names a template the tenant does not have.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownTemplate() => new("communication_unknown_template", "template_id", "The template does not exist.");

    /// <summary>The code already exists for the channel and language.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException DuplicateTemplate() => new("communication_duplicate_template", "channel", "A template with this code, channel and language already exists.");

    /// <summary>Placeholders lack a value.</summary>
    /// <param name="names">The missing names.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException MissingVariables(IEnumerable<string> names)
    {
        var list = string.Join(", ", names);
        return new(
            "communication_missing_variables",
            "variables",
            "Missing variables: " + list + ".",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["variables"] = list });
    }

    /// <summary>The invoice or quote does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DocumentNotFound() => new("communication_document_not_found", "Document not found.", parameters: null);

    /// <summary>The delivery does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException DeliveryNotFound() => new("communication_delivery_not_found", "Delivery not found.", parameters: null);

    /// <summary>The route names no channel.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException UnknownChannel() => new("communication_unknown_channel", "Unknown channel.", parameters: null);

    /// <summary>The channel is switched off.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ChannelDisabled() => new("communication_channel_disabled", "channel", "This channel is disabled.");

    /// <summary>The channel cannot be tested before it is configured.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ChannelNotConfigured() => new("communication_channel_not_configured", "channel", "Configure the channel before testing it.");

    /// <summary>The recipient does not have the shape of the channel.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException InvalidRecipient() => new("communication_invalid_recipient", "recipient", "The recipient is not valid for this channel.");

    /// <summary>The mail server is not public.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException NonPublicHost() => new("communication_non_public_host", "credentials.host", "The SMTP server must be a public host.");

    /// <summary>An enabled mail server channel lacks its host.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException HostRequired() => new("communication_smtp_host_required", "credentials.host", "The host of the SMTP server is required.");

    /// <summary>An enabled mail server channel lacks its sender address.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SenderRequired() => new("communication_smtp_sender_required", "credentials.from_address", "The sender address of the SMTP server is required.");
}
