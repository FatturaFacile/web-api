// <copyright file="HubErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PagoPaEbillHub;

/// <summary>The business errors of the eBill hub.</summary>
public static class HubErrors
{
    /// <summary>The biller profile does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException BillerNotFound() =>
        new("ebill_hub_biller_not_found", "The biller profile does not exist.", parameters: null);

    /// <summary>The customer does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException CustomerNotFound() =>
        new("ebill_hub_customer_not_found", "The customer does not exist.", parameters: null);

    /// <summary>The customer has no subscription of any biller.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SubscriptionNotFound() =>
        new("ebill_hub_subscription_not_found", "The customer has no eBill subscription.", parameters: null);

    /// <summary>No biller profile can send the invoice.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoBiller() =>
        new("ebill_hub_no_biller", "There is no active biller profile to send the invoice.");

    /// <summary>The biller profile is switched off.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BillerInactive() =>
        new("ebill_hub_biller_inactive", "The biller profile is not active.");

    /// <summary>The Biller ID of the profile is not a valid Biller ID of the network.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException BillerIdInvalid() =>
        new("ebill_hub_biller_id_invalid", "The Biller ID of the profile is not valid.");

    /// <summary>The invoice is not posted, or it is a pro forma invoice.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvoiceNotIssued() =>
        new("ebill_hub_invoice_not_issued", "Only an issued invoice can be sent.");

    /// <summary>The debtor approved or paid the invoice, so it cannot go through the fallback channel.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException FallbackNotAllowed() =>
        new("ebill_hub_fallback_not_allowed", "An invoice the debtor approved or paid cannot be sent through the fallback channel.");

    /// <summary>Only a rejected, failed or cancelled transmission can be sent again.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException RedispatchNotAllowed() =>
        new("ebill_hub_redispatch_not_allowed", "Only a rejected, failed or cancelled transmission can be sent again.");

    /// <summary>The company of a biller profile does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidCompany() =>
        RequestValidationException.ForField("company_id", "The selected company id is invalid.");

    /// <summary>The biller profile of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidBiller() =>
        RequestValidationException.ForField("biller_profile_id", "The selected biller profile id is invalid.");

    /// <summary>The customer of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidCustomer() =>
        RequestValidationException.ForField("customer_id", "The selected customer id is invalid.");

    /// <summary>The invoice of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidInvoice() =>
        RequestValidationException.ForField("invoice_id", "The selected invoice id is invalid.");

    /// <summary>A look-up cannot be built from the request or from the data of the customer.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException NothingToLookUp() =>
        RequestValidationException.ForField("customer_id", "The customer has no UID, e-mail address or eBill account to look up.");

    /// <summary>The UID of a request is not a valid UID.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidUid() =>
        RequestValidationException.ForField("uid", "The uid field format is invalid.");
}
