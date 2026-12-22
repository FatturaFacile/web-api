// <copyright file="EsterometroErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Esterometro;

/// <summary>The business errors of the self-invoices (Laravel "EsterometroException").</summary>
public static class EsterometroErrors
{
    /// <summary>The self-invoice does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException SelfInvoiceNotFound() =>
        new("esterometro_self_invoice_not_found", "The self-invoice does not exist.", parameters: null);

    /// <summary>The classification rule does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException RuleNotFound() =>
        new("esterometro_rule_not_found", "The classification rule does not exist.", parameters: null);

    /// <summary>The supplier invoice does not exist in the company.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException PassiveInvoiceNotFound() =>
        new("esterometro_passive_invoice_not_found", "The supplier invoice does not exist.", parameters: null);

    /// <summary>The self-invoice cannot go from a status to another.</summary>
    /// <param name="from">The current status.</param>
    /// <param name="to">The requested status.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException InvalidStateTransition(string from, string to) =>
        new("esterometro_invalid_state_transition", $"The self-invoice cannot go from {from} to {to}.", Parameters(("from", from), ("to", to)));

    /// <summary>The XML did not pass the validation.</summary>
    /// <param name="details">The reasons.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException XmlValidationFailed(string details) =>
        new("esterometro_xml_validation_failed", $"The FatturaPA file is not valid: {details}", Parameters(("details", details)));

    /// <summary>A datum of the supplier that the file needs is missing.</summary>
    /// <param name="field">The datum.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MissingSupplierData(string field) =>
        new("esterometro_missing_supplier_data", $"The supplier data is incomplete: {field}.", Parameters(("field", field)));

    /// <summary>A fiscal datum of the company that the file needs is missing.</summary>
    /// <param name="field">The datum.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException MissingTenantFiscalData(string field) =>
        new("esterometro_missing_tenant_fiscal_data", $"The fiscal data of the company is incomplete: {field}.", Parameters(("field", field)));

    /// <summary>The supplier invoice already has a self-invoice.</summary>
    /// <param name="passiveInvoiceId">The supplier invoice.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException DuplicateSelfInvoice(Guid passiveInvoiceId) =>
        new("esterometro_duplicate_self_invoice", $"A self-invoice already exists for the supplier invoice {passiveInvoiceId}.", Parameters(("id", passiveInvoiceId.ToString())));

    /// <summary>The channel refused the file.</summary>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception to throw.</returns>
    public static UpstreamFailureException SdiDispatchFailed(string reason) =>
        new("esterometro_sdi_dispatch_failed", $"The transmission to SDI failed: {reason}", Parameters(("reason", reason)));

    /// <summary>No exchange rate applies.</summary>
    /// <param name="currency">The currency.</param>
    /// <param name="date">The day.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException FxRateUnavailable(string currency, string date) =>
        new("esterometro_fx_rate_unavailable", $"No exchange rate from {currency} to EUR is available on {date}.", Parameters(("currency", currency), ("date", date)));

    /// <summary>The VAT registers could not be posted.</summary>
    /// <param name="reason">The reason.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException VatReconciliationFailed(string reason) =>
        new("esterometro_vat_reconciliation_failed", $"The VAT registers could not be reconciled: {reason}", Parameters(("reason", reason)));

    /// <summary>The self-invoice is in a status that does not allow the change.</summary>
    /// <param name="status">The current status.</param>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException SelfInvoiceLocked(string status) =>
        new("esterometro_self_invoice_locked", $"A self-invoice in the status {status} cannot be changed.", Parameters(("status", status)));

    /// <summary>The type or the country cannot change once the VAT registers were posted.</summary>
    /// <returns>The exception to throw.</returns>
    public static BusinessRuleViolationException ReconciledTypeLocked() =>
        new("esterometro_reconciled_type_locked", "The type and the country cannot change after the VAT registers were posted.", parameters: null);

    /// <summary>The self-invoice has no file to download.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException XmlNotAvailable() =>
        new("esterometro_xml_not_available", "The self-invoice has no FatturaPA file yet.", parameters: null);

    private static Dictionary<string, object?> Parameters(params (string Name, string Value)[] values) =>
        values.ToDictionary(v => v.Name, v => (object?)v.Value, StringComparer.Ordinal);
}
