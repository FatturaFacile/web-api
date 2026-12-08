// <copyright file="EbillPreflight.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SwissEbill;

namespace FatturaFacile.Application.SwissEbill.Payload;

/// <summary>
/// Lists every mandatory datum an invoice, its biller or its recipient still lack (Laravel "EbillPreflightService").
/// </summary>
public static class EbillPreflight
{
    private static readonly decimal[] VatRates = [8.1m, 2.6m, 3.8m, 0m];
    private static readonly decimal[] LegacyVatRates = [7.7m, 2.5m, 3.7m];

    /// <summary>
    /// Checks an invoice.
    /// </summary>
    /// <param name="data">The invoice data.</param>
    /// <param name="setting">The issuer.</param>
    /// <returns>The violations, empty when the eBill can be built.</returns>
    public static IReadOnlyList<EbillViolation> Violations(EbillInvoiceData data, EbillSetting? setting)
    {
        ArgumentNullException.ThrowIfNull(data);
        var violations = new List<EbillViolation>();
        CheckSetting(setting, violations);
        CheckInvoice(data, violations);
        CheckBiller(data, violations);
        CheckRecipient(data, violations);
        return violations;
    }

    private static void CheckSetting(EbillSetting? setting, List<EbillViolation> violations)
    {
        if (setting is not { EbillEnabled: true })
        {
            violations.Add(new("ebill_disabled", "settings.ebill_enabled"));
        }
        else if (string.IsNullOrEmpty(setting?.BillerId))
        {
            violations.Add(new("biller_id_missing", "settings.biller_id"));
        }
        else if (!BillerIdValidator.IsValid(setting?.BillerId))
        {
            violations.Add(new("biller_id_invalid", "settings.biller_id"));
        }
    }

    private static void CheckInvoice(EbillInvoiceData data, List<EbillViolation> violations)
    {
        var invoice = data.Invoice;
        if (!string.Equals(invoice.Status, InvoiceStatuses.Posted, StringComparison.Ordinal)
            || string.Equals(invoice.InvoiceType, InvoiceTypes.Proforma, StringComparison.Ordinal))
        {
            violations.Add(new("invoice_not_issued", "invoice.status"));
        }

        if (invoice.Currency is not ("CHF" or "EUR"))
        {
            violations.Add(new("currency_unsupported", "invoice.currency"));
        }

        if (invoice.DueDate is null)
        {
            violations.Add(new("due_date_missing", "invoice.due_date"));
        }

        if (data.Items.Count == 0)
        {
            violations.Add(new("lines_missing", "invoice.items"));
        }

        for (var index = 0; index < data.Items.Count; index++)
        {
            var rate = data.Items[index].TaxRate;
            if (!VatRates.Contains(rate) && !(invoice.Date.Year < 2024 && LegacyVatRates.Contains(rate)))
            {
                violations.Add(new("vat_rate_unsupported", string.Create(CultureInfo.InvariantCulture, $"invoice.items.{index}.tax_rate")));
            }
        }
    }

    private static void CheckBiller(EbillInvoiceData data, List<EbillViolation> violations)
    {
        var tenant = data.Tenant;
        if (EbillUid.Normalize(tenant?.UidNumber) is null)
        {
            violations.Add(new(string.IsNullOrWhiteSpace(tenant?.UidNumber) ? "biller_uid_missing" : "biller_uid_invalid", "biller.uid_number"));
        }

        if (tenant is null || (string.IsNullOrWhiteSpace(tenant.QrIban) && string.IsNullOrWhiteSpace(tenant.Iban)))
        {
            violations.Add(new("biller_iban_missing", "biller.iban"));
        }
        else if (EbillPaymentSlipResolver.Resolve(tenant, data.Invoice) is null)
        {
            violations.Add(new("qr_bill_invalid", "biller.qr_bill"));
        }
    }

    private static void CheckRecipient(EbillInvoiceData data, List<EbillViolation> violations)
    {
        var contact = data.Contact;
        if (contact is null)
        {
            violations.Add(new("recipient_missing", "recipient"));
            return;
        }

        if (string.IsNullOrWhiteSpace(contact.EbillRecipientId))
        {
            violations.Add(new("recipient_ebill_id_missing", "recipient.ebill_recipient_id"));
        }

        if (!string.Equals(contact.EbillStatus, EbillParticipantStatuses.Enrolled, StringComparison.Ordinal))
        {
            violations.Add(new("recipient_not_enrolled", "recipient.ebill_status"));
        }

        if (string.Equals(contact.EbillChannelType, EbillChannelTypes.B2bEnterprise, StringComparison.Ordinal)
            && EbillUid.Normalize(contact.UidNumber) is null)
        {
            violations.Add(new("recipient_uid_missing", "recipient.uid_number"));
        }

        if (EbillInvoiceData.DisplayName(contact).Length == 0)
        {
            violations.Add(new("recipient_name_missing", "recipient.name"));
        }

        if (string.IsNullOrWhiteSpace(data.Address?.PostalCode) || string.IsNullOrWhiteSpace(data.Address?.City))
        {
            violations.Add(new("recipient_address_missing", "recipient.address"));
        }
    }
}
