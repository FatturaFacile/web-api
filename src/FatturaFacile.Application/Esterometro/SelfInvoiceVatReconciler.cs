// <copyright file="SelfInvoiceVatReconciler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Application.ItalianVat.Sections;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Esterometro;
using FatturaFacile.Domain.ItalianVat;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Esterometro;

/// <summary>
/// Posts a self-invoice to both VAT registers (the sales and the purchase sectional) and books the neutral ledger entry (Laravel
/// "SelfInvoiceVatReconciliationService"). Call it inside a transaction.
/// </summary>
/// <param name="settingsReader">The settings.</param>
/// <param name="sections">The sectionals of the registers.</param>
/// <param name="recorder">The recorder of the registers.</param>
/// <param name="accounts">The default ledger accounts.</param>
/// <param name="poster">The poster of the ledger entries.</param>
/// <param name="logs">The history.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of a posting.")]
public sealed class SelfInvoiceVatReconciler(
    SelfInvoiceSettingsReader settingsReader,
    ItalianVatSectionProvider sections,
    ItalianVatRegisterRecorder recorder,
    LedgerDefaultAccounts accounts,
    LedgerSourcePoster poster,
    IRepository<SelfInvoiceSdiLog> logs,
    IUnitOfWork unitOfWork)
{
    /// <summary>The source type of the ledger entry.</summary>
    public const string JournalSource = "self_invoice";

    private const decimal Full = 100m;

    /// <summary>Posts the self-invoice, unless it was posted already.</summary>
    /// <param name="invoice">The self-invoice.</param>
    /// <param name="lines">Its lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">The sectionals of the registers are missing.</exception>
    public Task ReconcileAsync(SelfInvoice invoice, IReadOnlyList<SelfInvoiceLine> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        ArgumentNullException.ThrowIfNull(lines);
        return invoice.IsVatReconciled ? Task.CompletedTask : ReconcileCoreAsync(invoice, lines, cancellationToken);
    }

    private static ItalianVatSection? Pick(IReadOnlyList<ItalianVatSection> all, string code, string registerType) =>
        all.FirstOrDefault(s => string.Equals(s.Code, code, StringComparison.OrdinalIgnoreCase))
        ?? all.FirstOrDefault(s => string.Equals(s.RegisterType, registerType, StringComparison.Ordinal));

    private static ItalianVatRegisterInput EntryOf(SelfInvoice invoice, decimal rate, string? nature, bool sales, decimal deduction)
    {
        var entryDate = invoice.IntegrationDate;
        var type = invoice.DocumentType;
        var purchaseNumber = string.IsNullOrEmpty(invoice.OriginalInvoiceNumber) ? invoice.DocumentNumber : invoice.OriginalInvoiceNumber;
        var details = new ItalianVatDocumentDetails(
            sales ? "self_invoice" : "reverse_charge",
            sales ? entryDate : invoice.OriginalInvoiceDate ?? entryDate,
            sales ? invoice.DocumentNumber : purchaseNumber,
            type,
            invoice.SupplierId,
            invoice.SupplierName,
            invoice.SupplierVatNumber,
            sales ? "self_invoice_sales" : "self_invoice_purchase",
            invoice.Id,
            Notes: $"Esterometro {type} {(sales ? "output" : "input")} VAT");
        return new ItalianVatRegisterInput(entryDate, invoice.TaxableAmountEur, details)
        {
            VatRate = rate,
            VatAmount = invoice.VatAmountEur,
            VatNature = nature,
            ApplyProRata = !sales,
            DeductionPercentage = deduction,
        };
    }

    private async Task ReconcileCoreAsync(SelfInvoice invoice, IReadOnlyList<SelfInvoiceLine> lines, CancellationToken cancellationToken)
    {
        var settings = await settingsReader.FindAsync(cancellationToken).ConfigureAwait(false);
        var all = await sections.ListAsync(registerType: null, cancellationToken).ConfigureAwait(false);
        var salesSection = Pick(all, settings?.SalesVatSectionCode ?? SelfInvoiceSetting.DefaultSalesSection, ItalianVatVocabulary.Sales);
        var purchaseSection = Pick(all, settings?.PurchaseVatSectionCode ?? SelfInvoiceSetting.DefaultPurchaseSection, ItalianVatVocabulary.Purchases);
        var needsSales = SelfInvoiceDocumentTypes.PostsSalesRegisterEntry(invoice.DocumentType);
        var needsPurchase = SelfInvoiceDocumentTypes.PostsPurchaseRegisterEntry(invoice.DocumentType);
        if ((needsSales && salesSection is null) || (needsPurchase && purchaseSection is null))
        {
            throw EsterometroErrors.VatReconciliationFailed("Required VEN-AUT / ACQ-RC VAT sections are missing.");
        }

        var ordered = lines.OrderBy(l => l.LineNumber).ThenBy(l => l.Id).ToList();
        var rate = ordered.Count > 0 ? ordered[0].VatRate : 22m;
        var nature = ordered.Select(l => l.VatNature).FirstOrDefault(n => !string.IsNullOrEmpty(n));
        var deduction = invoice.VatAmountEur <= 0m ? Full : Math.Round(invoice.DeductibleVatEur / invoice.VatAmountEur * Full, 2, MidpointRounding.AwayFromZero);
        var sales = needsSales ? await recorder.RecordAsync(salesSection!, EntryOf(invoice, rate, nature, sales: true, Full), cancellationToken).ConfigureAwait(false) : null;
        var purchase = needsPurchase ? await recorder.RecordAsync(purchaseSection!, EntryOf(invoice, rate, nature, sales: false, deduction), cancellationToken).ConfigureAwait(false) : null;
        var journalId = await PostJournalAsync(invoice, settings, cancellationToken).ConfigureAwait(false);

        invoice.SalesVatEntryId = sales?.Id;
        invoice.PurchaseVatEntryId = purchase?.Id;
        invoice.JournalEntryId = journalId;
        invoice.IsVatReconciled = true;
        await logs.AddAsync(
            new SelfInvoiceSdiLog
            {
                SelfInvoiceId = invoice.Id,
                EventType = "VAT_RECONCILED",
                FromStatus = invoice.Status,
                ToStatus = invoice.Status,
                RawPayload = JsonSerializer.Serialize(new Dictionary<string, Guid?>(StringComparer.Ordinal)
                {
                    ["sales_vat_entry_id"] = sales?.Id,
                    ["purchase_vat_entry_id"] = purchase?.Id,
                    ["journal_entry_id"] = journalId,
                }),
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }

    private async Task<Guid?> PostJournalAsync(SelfInvoice invoice, SelfInvoiceSetting? settings, CancellationToken cancellationToken)
    {
        // TD20 charges no output VAT in the periodic settlement (the tax is paid with the F24): there is nothing to neutralize.
        var vat = Math.Round(invoice.VatAmountEur, 2, MidpointRounding.AwayFromZero);
        if (settings?.AutoPostJournal == false || !SelfInvoiceDocumentTypes.PostsSalesRegisterEntry(invoice.DocumentType) || vat <= 0m)
        {
            return null;
        }

        var deductible = Math.Round(invoice.DeductibleVatEur, 2, MidpointRounding.AwayFromZero);
        var nonDeductible = Math.Round(Math.Max(0m, vat - deductible), 2, MidpointRounding.AwayFromZero);
        var number = invoice.DocumentNumber;
        List<JournalPostingLine> journalLines = [];
        if (deductible > 0m)
        {
            journalLines.Add(new JournalPostingLine { AccountId = await accounts.InputVatAsync(cancellationToken).ConfigureAwait(false), DebitAmount = deductible, Description = $"Reverse charge input VAT ({number})" });
        }

        if (nonDeductible > 0m)
        {
            var account = settings?.NonDeductibleAccountId ?? await accounts.PurchaseExpenseAsync(cancellationToken).ConfigureAwait(false);
            journalLines.Add(new JournalPostingLine { AccountId = account, DebitAmount = nonDeductible, Description = $"Non-deductible reverse charge VAT ({number})" });
        }

        journalLines.Add(new JournalPostingLine { AccountId = await accounts.OutputVatAsync(cancellationToken).ConfigureAwait(false), CreditAmount = vat, Description = $"Reverse charge output VAT ({number})" });
        try
        {
            var posted = await poster.PostAsync(
                new SourcePosting(JournalSource, invoice.Id, invoice.IntegrationDate, $"Reverse charge VAT reconciliation {invoice.DocumentType} {number}", journalLines, number, "RC-" + number),
                cancellationToken).ConfigureAwait(false);
            return posted.Entry.Id;
        }
        catch (RequestValidationException)
        {
            // No open period contains the date, or the entry is refused: the neutral posting is skipped, as Laravel does.
            return null;
        }
    }
}
