// <copyright file="PagoPaErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.PagoPa;

/// <summary>The business errors of the PagoPA configurations and debt positions.</summary>
public static class PagoPaErrors
{
    /// <summary>The configuration does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ConfigNotFound() =>
        new("pagopa_config_not_found", "The PagoPA configuration does not exist.", parameters: null);

    /// <summary>The debt position does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException DebtPositionNotFound() =>
        new("pagopa_debt_position_not_found", "The debt position does not exist.", parameters: null);

    /// <summary>The flow of the settlement does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException FdrFlowNotFound() =>
        new("pagopa_fdr_flow_not_found", "The flow of the settlement does not exist.", parameters: null);

    /// <summary>The webhook address does not belong to a configuration that is in use.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException WebhookNotFound() =>
        new("pagopa_webhook_not_found", "Unknown webhook endpoint.", parameters: null);

    /// <summary>The signature of a webhook call is not the one of the configuration.</summary>
    /// <returns>The exception to throw.</returns>
    public static UnauthenticatedException InvalidSignature() =>
        new("pagopa_invalid_signature", "The webhook signature is not valid.");

    /// <summary>The debt position cannot be withdrawn any more.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException CancelNotAllowed() =>
        new("pagopa_cancel_not_allowed", "A debt position that was paid cannot be cancelled.");

    /// <summary>GPD did not withdraw the debt position.</summary>
    /// <returns>The exception to throw.</returns>
    public static UpstreamFailureException CancelFailed() =>
        new("pagopa_cancel_failed", "The services did not withdraw the debt position: it was not cancelled.");

    /// <summary>The payload of a receipt or a flow is not readable.</summary>
    /// <param name="messages">What is wrong with it.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidPayload(IReadOnlyList<string> messages)
    {
        ArgumentNullException.ThrowIfNull(messages);
        return new RequestValidationException(new Dictionary<string, IReadOnlyList<string>>(StringComparer.Ordinal) { ["payload"] = messages });
    }

    /// <summary>The flow of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidFlow() =>
        RequestValidationException.ForField("fdr_flow_id", "The selected fdr flow id is invalid.");

    /// <summary>The bank line of a request does not exist, is not a credit, or is already matched with another flow.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidBankLine() =>
        RequestValidationException.ForField("bank_statement_line_id", "The selected bank statement line id is invalid.");

    /// <summary>The configuration is switched off.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ConfigInactive() =>
        new("pagopa_config_inactive", "The PagoPA configuration is not active.");

    /// <summary>No IBAN receives the payment.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException NoIban() =>
        new("pagopa_no_iban", "The debt position has no IBAN to receive the payment: set a default IBAN or split rules.");

    /// <summary>The sandbox is not available in this installation.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SandboxNotAllowed() =>
        new("pagopa_sandbox_not_allowed", "The PagoPA sandbox is not available in production.");

    /// <summary>The services are not configured.</summary>
    /// <returns>The gateway exception to throw.</returns>
    public static Gateways.PagoPaGatewayException NotConfigured() =>
        new("The PagoPA services are not configured.", gatewayStatus: null, "not_configured");

    /// <summary>The configuration of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidConfig() =>
        RequestValidationException.ForField("config_id", "The selected config id is invalid.");

    /// <summary>The invoice of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidInvoice() =>
        RequestValidationException.ForField("invoice_id", "The selected invoice id is invalid.");

    /// <summary>The customer of a request does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidCustomer() =>
        RequestValidationException.ForField("customer_id", "The selected customer id is invalid.");

    /// <summary>The company of a configuration does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidCompany() =>
        RequestValidationException.ForField("company_id", "The selected company id is invalid.");

    /// <summary>The station is already used by another configuration of the creditor.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException StationTaken() =>
        RequestValidationException.ForField("station_id", "The station id has already been taken.");

    /// <summary>The aux digit 3 needs a segregation code.</summary>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException SegregationRequired() =>
        RequestValidationException.ForField("segregation_code", "The segregation code field is required when aux digit is 3.");

    /// <summary>An id of a batch does not exist, or belongs to another configuration.</summary>
    /// <param name="field">The field.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException InvalidBatchItem(string field)
    {
        ArgumentNullException.ThrowIfNull(field);
        return RequestValidationException.ForField(field, "The selected " + field.Replace('_', ' ') + " is invalid.");
    }

    /// <summary>The invoice is not in euro.</summary>
    /// <param name="currency">The currency of the invoice.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException NotEuro(string currency) =>
        RequestValidationException.ForField("invoice_id", "PagoPA payments are in EUR: the invoice is in " + currency + ".");

    /// <summary>A request field is wrong.</summary>
    /// <param name="field">The field.</param>
    /// <param name="message">The message.</param>
    /// <returns>The exception to throw.</returns>
    public static RequestValidationException Invalid(string field, string message) =>
        RequestValidationException.ForField(field, message);
}
