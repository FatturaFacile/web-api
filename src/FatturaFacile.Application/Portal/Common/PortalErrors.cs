// <copyright file="PortalErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Portal.Common;

/// <summary>
/// Exception factories for the customer portal module.
/// </summary>
public static class PortalErrors
{
    private const int OtpLockoutRetrySeconds = 60;

    /// <summary>Creates a 404 exception when the portal link is unknown or belongs to another area.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException LinkNotFound() =>
        new("portal_link_not_found", "Invalid or expired portal link.", parameters: null);

    /// <summary>Creates a 410 exception when the portal link has expired, was revoked, or was already used.</summary>
    /// <returns>The exception.</returns>
    public static GoneException LinkExpired() =>
        new("portal_link_expired", "This portal access link has expired or was already used.");

    /// <summary>Creates a 403 exception when a scoped link does not cover the requested resource.</summary>
    /// <param name="message">The error message.</param>
    /// <returns>The exception.</returns>
    public static ForbiddenAccessException Forbidden(string message = "This portal link does not give access to these records.") =>
        new("portal_forbidden", message);

    /// <summary>Creates a 401 exception when the portal bearer session is missing, invalid, or expired.</summary>
    /// <returns>The exception.</returns>
    public static UnauthenticatedException SessionRequired() =>
        new("portal.errors.session_required", "Portal session is required.");

    /// <summary>Creates a 404 exception when the portal branding cannot be resolved for the host or slug.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException PortalNotFound() =>
        new("portal_not_found", "Portal not found.", parameters: null);

    /// <summary>Creates a 404 exception when a portal record or file is not found.</summary>
    /// <param name="message">The error message.</param>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException ResourceNotFound(string message = "Resource not found.") =>
        new("portal_resource_not_found", message, parameters: null);

    /// <summary>Creates a 422 field violation when the one-time password is invalid or expired.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException OtpInvalid() =>
        new("otp", "portal.errors.otp_invalid", "The verification code is invalid or has expired.");

    /// <summary>Creates a 429 exception when too many invalid one-time passwords were submitted.</summary>
    /// <returns>The exception.</returns>
    public static TooManyRequestsException OtpLocked() =>
        new("portal.errors.otp_locked", "Too many invalid verification attempts.", OtpLockoutRetrySeconds);

    /// <summary>Creates a 422 field violation when an invoice cannot be paid online.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException InvoiceNotPayable() =>
        new("invoice_id", "sales.payment_link_not_payable", "This invoice has no payable online balance.");

    /// <summary>Creates a 422 field violation when the requested payment method is not supported.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException PaymentMethodNotSupported() =>
        new("payment_method", "PORTAL.PAYMENT_METHOD_NOT_SUPPORTED", "The selected payment method is not supported.");

    /// <summary>Creates a 404 exception when an invoice has no stored FatturaPA XML.</summary>
    /// <returns>The exception.</returns>
    public static EntityNotFoundException XmlNotAvailable() =>
        new("portal.errors.xml_not_available", "XML not available for this invoice.", parameters: null);

    /// <summary>Creates a 422 field violation when a quote has already been accepted.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException QuoteAlreadyAccepted() =>
        new("quote", "portal.errors.quote_already_accepted", "This quote has already been accepted.");

    /// <summary>Creates a 422 field violation when a quote cannot be accepted from its current status.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException QuoteNotAcceptable() =>
        new("quote", "portal.errors.quote_not_acceptable", "This quote cannot be accepted.");

    /// <summary>Creates a 422 field violation when an accepted quote cannot be rejected.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException QuoteAcceptedCannotReject() =>
        new("quote", "portal.errors.quote_accepted_cannot_reject", "An accepted quote cannot be rejected.");

    /// <summary>Creates a 422 field violation when a quote cannot be rejected from its current status.</summary>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException QuoteNotRejectable() =>
        new("quote", "portal.errors.quote_not_rejectable", "This quote cannot be rejected.");

    /// <summary>Creates a 422 field violation when a ticket target document does not belong to the customer.</summary>
    /// <param name="field">The field name (invoice_id, order_id, or ddt_id).</param>
    /// <returns>The exception.</returns>
    public static FieldRuleViolationException TicketTargetInvalid(string field) =>
        new(field, "portal.errors.ticket_target_invalid", "The selected document does not belong to this account.");
}
