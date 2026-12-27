// <copyright file="OmniErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.OmnichannelMessaging;

/// <summary>The refusals of the messaging endpoints.</summary>
public static class OmniErrors
{
    /// <summary>The account does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AccountNotFound() => new("omnichannel_account_not_found", "Messaging account not found.", parameters: null);

    /// <summary>The template does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException TemplateNotFound() => new("omnichannel_template_not_found", "Message template not found.", parameters: null);

    /// <summary>The template names an account the tenant does not have.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAccount() => new("omnichannel_unknown_account", "account_id", "The messaging account does not exist.");

    /// <summary>The conversation does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ThreadNotFound() => new("omnichannel_thread_not_found", "Conversation not found.", parameters: null);

    /// <summary>The consent does not exist for the tenant.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ConsentNotFound() => new("omnichannel_consent_not_found", "Consent not found.", parameters: null);

    /// <summary>The conversation has no usable account.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException AccountInactive() => new("omnichannel_account_inactive", "thread", "The messaging account of the conversation is not active.");

    /// <summary>The WhatsApp customer service window is over.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException WindowClosed() => new("omnichannel_window_closed", "body", "WhatsApp accepts free text only within 24 hours of the last message of the customer.");

    /// <summary>The telecom or privacy rules refuse the message.</summary>
    /// <param name="reason">The reason of the strategy.</param>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException Blocked(string reason)
    {
        ArgumentNullException.ThrowIfNull(reason);
        return reason switch
        {
            "opted_out" => new("omnichannel_opted_out", "body", "The recipient opted out."),
            "ch_not_mobile" or "it_not_mobile" => new("omnichannel_not_mobile", "body", "The recipient number is not a mobile number."),
            "it_alias_spoofing_blocked" => new("omnichannel_alias_not_registered", "body", "The SMS sender name is not registered and no numeric sender is configured."),
            _ => new("omnichannel_send_not_allowed", "body", "The message may not be sent to this recipient."),
        };
    }

    /// <summary>The number cannot be understood.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException InvalidPhone() => new("omnichannel_invalid_phone", "phone_e164", "The phone number is not valid.");

    /// <summary>The consent names a contact the tenant does not have.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownContact() => new("omnichannel_unknown_contact", "contact_id", "The contact does not exist.");

    /// <summary>The operator is not an active member.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException UnknownAssignee() => new("omnichannel_unknown_assignee", "user_id", "The user is not an active member of the company.");

    /// <summary>The account already has this code in this language.</summary>
    /// <returns>The exception (422).</returns>
    public static FieldRuleViolationException DuplicateTemplate() => new("omnichannel_duplicate_template", "template_code", "The account already has a template with this code and language.");

    /// <summary>The linked record does not exist.</summary>
    /// <returns>The error.</returns>
    public static EntityNotFoundException EntityNotFound() => new("omnichannel_entity_not_found", "Linked record not found.", parameters: null);

    /// <summary>The template cannot be sent.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TemplateUnusable() => new("omnichannel_template_unusable", "template_id", "The template is not active and approved, or its account is not active.");

    /// <summary>The account is of another channel.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException ChannelMismatch() => new("omnichannel_account_channel_mismatch", "account_id", "The account does not serve the channel of the template.");

    /// <summary>Telegram only answers people who wrote first.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException TelegramChatUnknown() => new("omnichannel_telegram_chat_unknown", "recipient_phone", "The contact has not written to the Telegram bot yet.");

    /// <summary>There is no payment link.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException PaymentLinkUnavailable() => new("omnichannel_payment_link_unavailable", "include_payment_link", "No online payment link is available for this record.");

    /// <summary>A placeholder has no value.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException MissingVariables() => new("omnichannel_missing_variables", "variables", "Some template variables have no value.");

    /// <summary>There is no PDF.</summary>
    /// <returns>The error.</returns>
    public static FieldRuleViolationException DocumentUnavailable() => new("omnichannel_document_unavailable", "attach_pdf", "No PDF document is available for this record.");
}
