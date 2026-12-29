// <copyright file="CertifiedMailErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// Factory methods for the certified mail errors.
/// </summary>
public static class CertifiedMailErrors
{
    /// <summary>The mailbox does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException AccountNotFound() =>
        new("certified_mail_account_not_found", "The mailbox does not exist.", parameters: null);

    /// <summary>The message does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException MessageNotFound() =>
        new("certified_mail_message_not_found", "The certified message does not exist.", parameters: null);

    /// <summary>The deadline does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DeadlineNotFound() =>
        new("certified_mail_deadline_not_found", "The deadline does not exist.", parameters: null);

    /// <summary>The mailbox address is already registered.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException AddressTaken() =>
        RequestValidationException.ForField("address", "The address has already been taken.");

    /// <summary>The record type is not known.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException EntityTypeInvalid() =>
        new("certified_mail_entity_type_invalid", "The type of record is not valid.");

    /// <summary>The organization certificate cannot be read.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CertificateInvalid() =>
        new("certified_mail_certificate_invalid", "The organization certificate is not a valid PEM certificate.");

    /// <summary>The reply template does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException TemplateNotFound() =>
        new("certified_mail_template_not_found", "The reply template does not exist.", parameters: null);

    /// <summary>The stored file does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FileNotFound() =>
        new("certified_mail_file_not_found", "The file does not exist.", parameters: null);

    /// <summary>A system template cannot be changed or removed.</summary>
    /// <returns>The exception to throw.</returns>
    public static ForbiddenAccessException TemplateSystemReadonly() =>
        new("certified_mail_template_system_readonly", "System templates cannot be changed.");

    /// <summary>The code is used by another template of the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException CodeTaken() =>
        RequestValidationException.ForField("code", "The code has already been taken.");

    /// <summary>The assignee is not a member.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException AssigneeNotMember() =>
        new("certified_mail_assignee_not_member", "The person is not a member of the company.");

    /// <summary>The record to link does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException EntityNotFound() =>
        new("certified_mail_entity_not_found", "The record to link does not exist.");

    /// <summary>An assigned message cannot be unassigned by triage.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException TriageInvalid() =>
        new("certified_mail_triage_invalid", "The status cannot be set on this message.");

    /// <summary>The mailbox cannot send.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException AccountInactive() =>
        new("certified_mail_account_inactive", "The mailbox of the message is not active.");

    /// <summary>No recipient.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ReplyWithoutRecipient() =>
        new("certified_mail_reply_no_recipient", "The reply has no recipient.");

    /// <summary>The channel refused the message.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SendFailed() =>
        new("certified_mail_send_failed", "The message could not be sent.");

    /// <summary>The bundle was already handed over.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException AlreadyPreserved() =>
        new("certified_mail_already_preserved", "The envelope is already in the digital preservation.");
}
