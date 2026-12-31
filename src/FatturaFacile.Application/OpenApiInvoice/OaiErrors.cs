// <copyright file="OaiErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The refusals of the endpoints.</summary>
public static class OaiErrors
{
    /// <summary>No token is stored.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException TokenMissing() => new(409, "token_missing", "No OpenAPI.com token is stored for this company.");

    /// <summary>The integration is off.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException IntegrationDisabled() => new(409, "integration_disabled", "The integration is disabled for this company.");

    /// <summary>The domain has no callback events.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException NoCallbackEvents() => new(422, "no_callback_events", "This domain has no callback events.");

    /// <summary>The configuration does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ConfigurationNotFound() => new("configuration_not_found", "Configuration not found.", parameters: null);

    /// <summary>The logged call does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException LogNotFound() => new("record_not_found", "Record not found.", parameters: null);

    /// <summary>Stores and cash registers exist in Italy only.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException ItalianOnly() => new(422, "italian_only", "Stores and cash registers exist for Italian companies only.");

    /// <summary>The Annuaire exists in France only.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException FrenchOnly() => new(422, "french_only", "The Annuaire exists for French companies only.");

    /// <summary>The service created a record without telling its identifier.</summary>
    /// <returns>The exception (502).</returns>
    public static OaiException IdentifierMissing() => new(502, "gateway_error", "OpenAPI.com answered without an identifier.");

    /// <summary>The cashier does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException CashierNotFound() => new("cashier_not_found", "Cashier not found.", parameters: null);

    /// <summary>The callback does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException WebhookEventNotFound() => new("webhook_event_not_found", "Callback not found.", parameters: null);

    /// <summary>The store event does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException StoreEventNotFound() => new("store_event_not_found", "Event not found.", parameters: null);

    /// <summary>The French report does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException EreportNotFound() => new("ereport_not_found", "Report not found.", parameters: null);

    /// <summary>The receipt does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ReceiptNotFound() => new("receipt_not_found", "Receipt not found.", parameters: null);

    /// <summary>The invoice does not exist for the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException InvoiceNotFound() => new("invoice_not_found", "Invoice not found.", parameters: null);

    /// <summary>The service never told an identifier for the receipt.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException ReceiptNotTransmitted() => new(409, "receipt_not_transmitted", "The receipt has no identifier at OpenAPI.com yet.");

    /// <summary>Receipts have no list of returnable items.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException ReturnableItemsOnlyForEReceipts() => new(422, "returnable_items_e_receipt_only", "Returnable items are listed for e-receipts only.");

    /// <summary>The XML declares a document type or entities.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException XmlForbiddenDoctype() => new(422, "xml_forbidden_doctype", "The XML must not declare a DOCTYPE.");

    /// <summary>The XML cannot be parsed.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException XmlNotWellFormed() => new(422, "xml_not_well_formed", "The XML is not well formed.");

    /// <summary>The XML is another document.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException XmlNotFattura() => new(422, "xml_not_fattura", "The XML is not a FatturaPA document.");

    /// <summary>No enabled company has this webhook address.</summary>
    /// <returns>The exception (404).</returns>
    public static OaiException UnknownWebhook() => new(404, "unknown_webhook", "Unknown webhook endpoint.");

    /// <summary>The webhook secret is wrong or missing.</summary>
    /// <returns>The exception (401).</returns>
    public static OaiException InvalidSignature() => new(401, "invalid_signature", "The webhook secret is not valid.");

    /// <summary>The callback body is not a JSON object.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException InvalidPayload() => new(422, "invalid_payload", "The callback body must be a JSON object.");

    /// <summary>The invoice has no identifier at the service.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException InvoiceNotTransmitted() => new(409, "invoice_not_transmitted", "The invoice has not reached OpenAPI.com yet.");

    /// <summary>Only a transmission that failed before reaching the service is queued again.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException InvoiceNotRetryable() =>
        new(409, "invoice_not_retryable", "Only a transmission that failed without an identifier can be retried.");

    /// <summary>The service may hold the document already.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException InvoiceDeliveryUnknown() =>
        new(409, "invoice_delivery_unknown", "The document may have reached OpenAPI.com: check there, then retry with confirm_not_delivered.");

    /// <summary>A document with the same number and date is known to the service.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException InvoiceAlreadyReceived() =>
        new(409, "invoice_already_received", "OpenAPI.com already holds a document with this number and date.");

    /// <summary>The invoice takes no lifecycle response.</summary>
    /// <returns>The exception (422).</returns>
    public static OaiException ResponseNotSupported() =>
        new(422, "response_not_supported", "Only a French invoice that reached the platform takes a lifecycle response.");

    /// <summary>There is no XML or PDF to give.</summary>
    /// <returns>The exception (404).</returns>
    public static OaiException DocumentUnavailable() => new(404, "document_unavailable", "The document is not available for this invoice.");

    /// <summary>The invoice has no attachment at that position.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException AttachmentNotFound() => new("attachment_not_found", "Attachment not found.", parameters: null);

    /// <summary>The attachment cannot be fetched any more.</summary>
    /// <returns>The exception (409).</returns>
    public static OaiException AttachmentUnavailable() =>
        new(409, "attachment_unavailable", "The attachment cannot be downloaded: refresh the invoice to obtain a new link.");

    /// <summary>Translates an error answer of the service.</summary>
    /// <param name="reply">The answer.</param>
    /// <returns>The exception.</returns>
    public static OaiException FromReply(OaiGatewayReply reply)
    {
        ArgumentNullException.ThrowIfNull(reply);
        var code = CodeFor(reply.Status);
        var extensions = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["remote_status"] = reply.Status,
            ["remote_message"] = reply.ErrorMessage,
            ["remote_code"] = reply.ErrorCode,
            ["remote_errors"] = reply.Body?["data"]?.DeepClone(),
        };
        return new OaiException(StatusFor(reply.Status), code, reply.ErrorMessage, extensions);
    }

    /// <summary>Gets the stable code of a remote status.</summary>
    /// <param name="status">The remote status, 0 when unreachable.</param>
    /// <returns>The code.</returns>
    public static string CodeFor(int status) => status switch
    {
        0 => "gateway_unreachable",
        401 => "gateway_unauthorized",
        402 => "gateway_payment_required",
        403 => "gateway_forbidden",
        404 => "gateway_not_found",
        409 => "gateway_conflict",
        422 => "gateway_rejected",
        424 => "gateway_dependency_failed",
        429 => "gateway_rate_limited",
        >= 500 => "gateway_unavailable",
        _ => "gateway_error",
    };

    private static int StatusFor(int status) => status switch
    {
        0 => 503,
        404 => 404,
        409 => 409,
        429 => 429,
        >= 500 => 502,
        _ => 422,
    };
}
