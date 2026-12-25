// <copyright file="WithholdingRecipientErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>The business errors of the withholding recipients module.</summary>
public static class WithholdingRecipientErrors
{
    /// <summary>The recipient does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RecipientNotFound() =>
        new("withholding_recipients_recipient_not_found", "The recipient does not exist.", parameters: null);

    /// <summary>The declaration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CertificateNotFound() =>
        new("withholding_recipients_certificate_not_found", "The declaration does not exist.", parameters: null);

    /// <summary>The settlement does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SettlementNotFound() =>
        new("withholding_recipients_settlement_not_found", "The compensation does not exist.", parameters: null);

    /// <summary>Compensations were posted, so the regime is frozen.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RegimeLocked() =>
        new("withholding_recipients_regime_locked", "The regime cannot change once compensations have been posted.");

    /// <summary>Compensations were posted, so the recipient cannot be deleted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RecipientHasSettlements() =>
        new("withholding_recipients_recipient_has_settlements", "A recipient with posted compensations cannot be deleted.");

    /// <summary>Only agents declare the reduced withholding.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException CertificateNotApplicable() =>
        new("withholding_recipients_certificate_not_applicable", "Only agents can declare the reduced withholding.");

    /// <summary>The recipient is not active.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException RecipientInactive() =>
        new("withholding_recipients_recipient_inactive", "The recipient is not active.");

    /// <summary>The service is dated after the payment.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ServiceAfterPayment() =>
        new("withholding_recipients_service_after_payment", "The service cannot be dated after the payment.");

    /// <summary>Nothing would be paid.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NetNotPositive() =>
        new("withholding_recipients_net_not_positive", "The net payable amount is not positive.");

    /// <summary>No INL communication was sent.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InlMissing() =>
        new("withholding_recipients_inl_notification_missing", "Payment blocked: no INL preventive communication has been sent for this worker.");

    /// <summary>The INL communication was sent after the work started.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InlLate() =>
        new("withholding_recipients_inl_notification_late", "Payment blocked: the INL communication was sent after the work started.");

    /// <summary>The INL communication does not cover the service.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InlExpired() =>
        new("withholding_recipients_inl_notification_expired", "Payment blocked: the INL communication does not cover the date of the service.");

    /// <summary>The INL communication does not exist.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException InlNotificationNotFound() =>
        new("withholding_recipients_inl_notification_not_found", "The INL communication does not exist.", parameters: null);

    /// <summary>Only occasional workers have INL communications.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException InlNotApplicable() =>
        new("withholding_recipients_inl_not_applicable", "Only occasional workers need the INL communication.");

    /// <summary>A cancelled communication cannot be sent.</summary>
    /// <returns>The exception.</returns>
    public static BusinessRuleViolationException InlCancelled() =>
        new("withholding_recipients_inl_cancelled", "A cancelled communication cannot be sent.");
}
