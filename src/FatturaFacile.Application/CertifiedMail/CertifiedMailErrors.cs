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
}
