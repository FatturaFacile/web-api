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
