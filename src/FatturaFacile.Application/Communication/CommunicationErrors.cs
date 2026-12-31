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

    /// <summary>The campaign does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CampaignNotFound() => new("communication_campaign_not_found", "Campaign not found.", parameters: null);

    /// <summary>The campaign can no longer be changed or sent.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CampaignLocked() => new("communication_campaign_locked", "status", "This campaign can no longer be changed.");

    /// <summary>The campaign cannot be cancelled.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CampaignNotCancellable() => new("communication_campaign_not_cancellable", "status", "Only a draft or scheduled campaign can be cancelled.");

    /// <summary>The conversation does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ConversationNotFound() => new("communication_conversation_not_found", "Conversation not found.", parameters: null);

    /// <summary>A closed conversation cannot be answered.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ConversationClosed() => new("communication_conversation_closed", "status", "A closed conversation cannot be answered.");

    /// <summary>The member cannot take conversations.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAssignee() => new("communication_unknown_assignee", "user_id", "The user is not an active member of the company.");

    /// <summary>The webhook body is not a JSON object with the expected members.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException InvalidWebhookBody() => new("communication_invalid_webhook_body", "body", "The body is not valid JSON.");

    /// <summary>The same signed webhook call was already accepted.</summary>
    /// <returns>The exception (409).</returns>
    public static ConflictException WebhookReplayed() => new("communication_webhook_replayed", "This delivery was already accepted.");

    /// <summary>The segment does not exist for the tenant.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SegmentNotFound() => new("communication_segment_not_found", "segment_id", "The segment does not exist.");

    /// <summary>The campaign has no audience.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException SegmentRequired() => new("communication_segment_required", "segment_id", "Choose a segment first.");

    /// <summary>The stored segment uses a filter that is not supported.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException InvalidSegment() => new("communication_invalid_segment", "segment_id", "The filters of the segment are not supported.");

    /// <summary>A campaign with a recipient list cannot also use a segment.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException CampaignHasList() =>
        new("communication_campaign_has_list", "segment_id", "Remove the recipient list before choosing a segment.");

    /// <summary>A recipient list only works by e-mail.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ListEmailOnly() => new("communication_list_email_only", "channel", "A recipient list can only be sent by e-mail.");

    /// <summary>The campaign has no recipient list.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ListRequired() => new("communication_list_required", "list", "Add a recipient list first.");

    /// <summary>The text holds no usable recipient.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ListInvalid() => new("communication_list_invalid", "text", "The list holds no valid e-mail address.");

    /// <summary>The list is over its limits.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ListTooLarge() =>
        new("communication_list_too_large", "text", "A list holds at most 1000 recipients and 30 columns.");

    /// <summary>The chosen column of the address does not exist.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownEmailColumn() => new("communication_list_unknown_column", "email_column", "The column does not exist.");

    /// <summary>The list has no recipient at this position.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ListRecipientNotFound() => new("communication_list_recipient_not_found", "Recipient not found.", parameters: null);

    /// <summary>An operational notice is only allowed with a recipient list.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException ServiceNeedsList() =>
        new("communication_service_needs_list", "purpose", "An operational notice needs its own recipient list.");

    /// <summary>The text holds braces that are not a merge field.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException StrayBraces() =>
        new("communication_stray_braces", "body", "Write merge fields as {{name}}, in lower case and without spaces.");

    /// <summary>The contact does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ContactNotFound() => new("communication_contact_not_found", "Contact not found.", parameters: null);

    /// <summary>The document has nobody to send to.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException NoRecipient() => new("communication_no_recipient", "recipient", "Enter a recipient: the contact has none for this channel.");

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
