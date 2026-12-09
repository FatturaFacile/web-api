// <copyright file="AnomalyGuardService.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AiCognitive.Accounting;
using FatturaFacile.Application.AiCognitive.Suggestions;
using FatturaFacile.Domain.AiCognitive;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AiCognitive.Insights;

/// <summary>
/// The compliance and anomaly guard (Laravel "AnomalyGuardService"). The checks are deterministic rules, so every flag can be explained
/// and audited without a model: duplicate invoices, a supplier IBAN that differs from the master data (business email compromise), VAT
/// rates that are not statutory for the jurisdiction, and the statutory fields missing before a Swiss QR-bill or an Italian SDI XML is
/// produced. Each finding is a suggestion of kind "anomaly" in the review queue; IBANs are shown only by their first and last digits.
/// </summary>
/// <param name="suggestions">The review queue.</param>
/// <param name="passiveInvoices">The received invoices.</param>
/// <param name="salesInvoices">The issued invoices.</param>
/// <param name="items">The lines of the issued invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="queryExecutor">The query executor.</param>
/// <param name="clock">The clock.</param>
public sealed partial class AnomalyGuardService(
    SuggestionService suggestions,
    IRepository<PassiveInvoice> passiveInvoices,
    IRepository<Invoice> salesInvoices,
    IRepository<InvoiceItem> items,
    IRepository<Contact> contacts,
    IQueryExecutor queryExecutor,
    IDateTimeProvider clock)
{
    /// <summary>The days of invoices the duplicate check looks back over.</summary>
    public const int DuplicateWindowDays = 365;

    /// <summary>The difference between two amounts that still counts as equal.</summary>
    public const decimal AmountTolerance = 0.01m;

    /// <summary>The days between two invoices of the same amount that count as a duplicate.</summary>
    public const int DuplicateAmountDays = 7;

    /// <summary>The days of invoices a tenant scan covers when the caller gives no count.</summary>
    public const int DefaultScanDays = 30;

    private const string SystemSource = "system";

    private const string Critical = "critical";

    private const string High = "high";

    private const string Normal = "normal";

    [GeneratedRegex(@"[^A-Za-z0-9]", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex NotAlphanumeric { get; }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant, matchTimeoutMilliseconds: 1000)]
    private static partial Regex Spaces { get; }

    [GeneratedRegex(@"<IBAN>\s*(?<iban>[A-Za-z0-9 ]+?)\s*</IBAN>", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex XmlIban { get; }

    /// <summary>Normalises an invoice number for comparison: upper case letters and digits only.</summary>
    /// <param name="number">The invoice number.</param>
    /// <returns>The normalised number.</returns>
    public static string NormalizeNumber(string? number) => NotAlphanumeric.Replace(number ?? string.Empty, string.Empty).ToUpperInvariant();

    /// <summary>Normalises an IBAN: upper case without spaces.</summary>
    /// <param name="iban">The IBAN.</param>
    /// <returns>The normalised IBAN.</returns>
    public static string NormalizeIban(string? iban) => Spaces.Replace(iban ?? string.Empty, string.Empty).ToUpperInvariant();

    /// <summary>Shows an IBAN by its first and last four characters.</summary>
    /// <param name="iban">The normalised IBAN.</param>
    /// <returns>The masked IBAN.</returns>
    public static string Mask(string iban)
    {
        ArgumentNullException.ThrowIfNull(iban);
        var edge = Math.Min(4, iban.Length);
        return iban[..edge] + new string('*', Math.Max(0, iban.Length - 8)) + iban[^edge..];
    }

    /// <summary>Reads the payment IBAN of a received invoice: line 4 of a Swiss QR-bill payload or the IBAN tag of a FatturaPA XML.</summary>
    /// <param name="qrPayload">The raw QR-bill payload.</param>
    /// <param name="xmlPayload">The FatturaPA XML.</param>
    /// <returns>The normalised IBAN, or <see langword="null"/> when the invoice carries none.</returns>
    public static string? IncomingIban(string? qrPayload, string? xmlPayload)
    {
        if (!string.IsNullOrEmpty(qrPayload))
        {
            var lines = qrPayload.Split(["\r\n", "\r", "\n"], StringSplitOptions.None);
            if (lines.Length > 3 && string.Equals(lines[0], "SPC", StringComparison.Ordinal) && lines[3].Length > 0)
            {
                return NormalizeIban(lines[3]);
            }
        }

        var match = XmlIban.Match(xmlPayload ?? string.Empty);
        return match.Success ? NormalizeIban(match.Groups["iban"].Value) : null;
    }

    /// <summary>Scans the invoices of the last days (issued and received) of the tenant.</summary>
    /// <param name="days">The days to look back.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions of the findings.</returns>
    public async Task<IReadOnlyList<CognitiveSuggestion>> ScanTenantAsync(int days, CancellationToken cancellationToken)
    {
        var since = DateOnly.FromDateTime(clock.UtcNow).AddDays(-days);
        var found = new List<CognitiveSuggestion>();
        var received = await queryExecutor
            .ToListAsync(passiveInvoices.Query().Where(i => i.Date >= since).OrderBy(i => i.Date).ThenBy(i => i.Id), cancellationToken)
            .ConfigureAwait(false);
        foreach (var invoice in received)
        {
            found.AddRange(await ScanPassiveAsync(invoice, cancellationToken).ConfigureAwait(false));
        }

        var issued = await queryExecutor
            .ToListAsync(salesInvoices.Query().Where(i => i.Date >= since).OrderBy(i => i.Date).ThenBy(i => i.Id), cancellationToken)
            .ConfigureAwait(false);
        foreach (var invoice in issued)
        {
            found.AddRange(await ScanSalesAsync(invoice, cancellationToken).ConfigureAwait(false));
        }

        return found;
    }

    /// <summary>Scans one received invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions of the findings; none when the invoice does not exist.</returns>
    public async Task<IReadOnlyList<CognitiveSuggestion>> ScanPassiveInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await passiveInvoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        return invoice is null ? [] : await ScanPassiveAsync(invoice, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>Scans one issued invoice.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suggestions of the findings; none when the invoice does not exist.</returns>
    public async Task<IReadOnlyList<CognitiveSuggestion>> ScanSalesInvoiceAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var invoice = await salesInvoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false);
        return invoice is null ? [] : await ScanSalesAsync(invoice, cancellationToken).ConfigureAwait(false);
    }

    private static Finding Duplicate(Guid invoiceId, Guid other, bool sameNumber, bool sameAmount) => new(
        "duplicate_invoice",
        High,
        invoiceId.ToString("D"),
        "passive_invoice",
        JsonSerializer.SerializeToNode(new { duplicate_of = other, same_number = sameNumber, same_amount_within_7_days = sameAmount })!.AsObject(),
        0.9m,
        "Another invoice of the same supplier has the same number or the same amount within a week.");

    private static List<string> MissingFields(Invoice invoice, Contact? contact, string jurisdiction)
    {
        var missing = new List<string>();
        if (contact is null || (string.IsNullOrEmpty(contact.CompanyName) && string.IsNullOrEmpty(contact.LastName)))
        {
            missing.Add("customer_name");
        }

        if (invoice.DueDate is null)
        {
            missing.Add("due_date");
        }

        if (string.Equals(jurisdiction, "IT", StringComparison.Ordinal) && contact is not null && string.Equals(string.IsNullOrEmpty(contact.Country) ? "IT" : contact.Country, "IT", StringComparison.Ordinal))
        {
            if (string.IsNullOrEmpty(contact.VatNumber) && string.IsNullOrEmpty(contact.FiscalCode))
            {
                missing.Add("customer_vat_or_fiscal_code");
            }

            if (string.IsNullOrEmpty(contact.SdiCode) && string.IsNullOrEmpty(contact.Pec))
            {
                missing.Add("sdi_code_or_pec");
            }
        }

        return missing;
    }

    private async Task<IReadOnlyList<CognitiveSuggestion>> ScanPassiveAsync(PassiveInvoice invoice, CancellationToken cancellationToken)
    {
        var findings = new List<Finding>();
        var number = NormalizeNumber(invoice.InvoiceNumber);
        var from = DateOnly.FromDateTime(clock.UtcNow).AddDays(-DuplicateWindowDays);
        var others = await queryExecutor
            .ToListAsync(
                passiveInvoices.Query()
                    .Where(i => i.Id != invoice.Id && i.SupplierId == invoice.SupplierId && i.Date >= from)
                    .OrderBy(i => i.Date).ThenBy(i => i.Id)
                    .Select(i => new { i.Id, i.InvoiceNumber, i.Date, i.TotalAmount }),
                cancellationToken)
            .ConfigureAwait(false);
        foreach (var other in others)
        {
            var sameNumber = string.Equals(NormalizeNumber(other.InvoiceNumber), number, StringComparison.Ordinal);
            var sameAmount = Math.Abs(other.TotalAmount - invoice.TotalAmount) <= AmountTolerance
                && Math.Abs(other.Date.DayNumber - invoice.Date.DayNumber) <= DuplicateAmountDays;
            if (sameNumber || sameAmount)
            {
                findings.Add(Duplicate(invoice.Id, other.Id, sameNumber, sameAmount));
                break;
            }
        }

        var incoming = IncomingIban(invoice.QrRawPayload, invoice.XmlPayload);
        var master = (await queryExecutor
            .ToListAsync(contacts.Query().Where(c => c.Id == invoice.SupplierId).Select(c => c.Iban).Take(1), cancellationToken)
            .ConfigureAwait(false)).FirstOrDefault();
        if (incoming is not null && !string.IsNullOrEmpty(master) && !string.Equals(NormalizeIban(master), incoming, StringComparison.Ordinal))
        {
            findings.Add(new Finding(
                "iban_change",
                Critical,
                invoice.Id.ToString("D"),
                "passive_invoice",
                JsonSerializer.SerializeToNode(new { invoice_iban = Mask(incoming), master_iban = Mask(NormalizeIban(master)) })!.AsObject(),
                0.95m,
                "The payment IBAN on the invoice differs from the IBAN of the supplier master data: call the supplier on a known number before paying (business email compromise)."));
        }

        return await EmitAsync(findings, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<CognitiveSuggestion>> ScanSalesAsync(Invoice invoice, CancellationToken cancellationToken)
    {
        var findings = new List<Finding>();
        var jurisdiction = invoice.Jurisdiction.ToUpperInvariant();
        var rates = StatutoryVatRates.For(jurisdiction);
        var invoiceId = invoice.Id.ToString("D");

        // The lines carry no nature code of their own in this API: a nature on the invoice exempts its lines.
        if (!invoice.ReverseCharge && string.IsNullOrEmpty(invoice.VatNature))
        {
            var lines = await queryExecutor
                .ToListAsync(items.Query().Where(i => i.InvoiceId == invoice.Id).OrderBy(i => i.Position).Select(i => new { i.Id, i.TaxRate }), cancellationToken)
                .ConfigureAwait(false);
            var bad = lines.Where(l => !StatutoryVatRates.IsStatutory(l.TaxRate, jurisdiction)).Select(l => new { item_id = l.Id, tax_rate = l.TaxRate }).ToList();
            if (bad.Count > 0)
            {
                findings.Add(new Finding(
                    "vat_rate_mismatch",
                    High,
                    invoiceId,
                    "invoice",
                    JsonSerializer.SerializeToNode(new { jurisdiction, statutory_rates = rates, items = bad })!.AsObject(),
                    0.9m,
                    "A line uses a VAT rate that is not statutory for " + jurisdiction + "."));
            }
        }

        var contact = (await queryExecutor
            .ToListAsync(contacts.Query().Where(c => c.Id == invoice.ContactId).Take(1), cancellationToken)
            .ConfigureAwait(false)).FirstOrDefault();
        var missing = MissingFields(invoice, contact, jurisdiction);
        if (missing.Count > 0)
        {
            var target = string.Equals(jurisdiction, "CH", StringComparison.Ordinal) ? "Swiss QR-bill" : "SDI XML";
            findings.Add(new Finding(
                "missing_statutory_fields",
                Normal,
                invoiceId,
                "invoice",
                JsonSerializer.SerializeToNode(new { missing, target })!.AsObject(),
                0.85m,
                $"Fields required for the {target} are missing: {string.Join(", ", missing)}."));
        }

        return await EmitAsync(findings, cancellationToken).ConfigureAwait(false);
    }

    private async Task<IReadOnlyList<CognitiveSuggestion>> EmitAsync(IReadOnlyList<Finding> findings, CancellationToken cancellationToken)
    {
        var created = new List<CognitiveSuggestion>();
        foreach (var finding in findings)
        {
            var payload = JsonSerializer.SerializeToNode(new
            {
                rule = finding.Rule,
                severity = finding.Severity,
                subject_type = finding.SubjectType,
                subject_id = finding.SubjectId,
                details = finding.Details,
            })!.AsObject();
            var citations = JsonSerializer.SerializeToNode(new[] { new { type = finding.SubjectType, reference = finding.SubjectId } })!.AsArray();
            var urgent = string.Equals(finding.Severity, Critical, StringComparison.Ordinal) || string.Equals(finding.Severity, High, StringComparison.Ordinal);
            created.Add(await suggestions.ProposeAsync(
                new SuggestionProposal(
                    SuggestionKinds.Anomaly,
                    SystemSource,
                    payload,
                    finding.Confidence,
                    finding.Rule + ":" + finding.SubjectId,
                    SourceText: null,
                    FieldConfidences: null,
                    Amount: null,
                    finding.Reasoning,
                    citations,
                    urgent ? SuggestionPriorities.High : SuggestionPriorities.Normal),
                cancellationToken).ConfigureAwait(false));
        }

        return created;
    }

    private sealed record Finding(string Rule, string Severity, string SubjectId, string SubjectType, JsonObject Details, decimal Confidence, string Reasoning);
}
