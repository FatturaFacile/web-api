// <copyright file="AssociationFeeLedgerBridge.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Invoices;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Associations.Common;

/// <summary>
/// Takes a fee payment to the accounts through the flow every sale uses: a posted sales document numbered with the receipt,
/// outside the invoice series, and its collection. A reversal removes the collection and credits the document back.
/// </summary>
/// <param name="issuer">The document issuer.</param>
/// <param name="invoices">The documents.</param>
/// <param name="lines">The document lines.</param>
/// <param name="payments">The collections.</param>
/// <param name="applications">The credit note applications.</param>
/// <param name="paymentJournal">The collection posting.</param>
/// <param name="poster">The ledger posting.</param>
/// <param name="defaults">The default accounts.</param>
/// <param name="currency">The accounting currency.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="tenants">The companies.</param>
/// <param name="tenantProvider">The tenant provider.</param>
[System.Diagnostics.CodeAnalysis.SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class AssociationFeeLedgerBridge(
    InvoiceIssuer issuer,
    IRepository<Invoice> invoices,
    InvoiceLineStore lines,
    IRepository<InvoicePayment> payments,
    IRepository<InvoiceCreditApplication> applications,
    IInvoicePaymentJournalPoster paymentJournal,
    LedgerSourcePoster poster,
    LedgerDefaultAccounts defaults,
    AccountingCurrency currency,
    ITenantCalendar calendar,
    IRepository<Tenant> tenants,
    ITenantProvider tenantProvider)
{
    /// <summary>Number of the credit note that reverses a receipt: the receipt number with this prefix, outside every series.</summary>
    public const string CreditNotePrefix = "NC-";

    private const string RevenueSource = "association_fee_revenue";

    private static readonly decimal[] RoundingSteps = [0m, 0.01m, -0.01m];

    /// <summary>Issues the posted document of a payment and records its collection. Nothing is committed.</summary>
    /// <param name="assignment">The fee.</param>
    /// <param name="receiptNumber">The receipt number.</param>
    /// <param name="amount">The amount paid, VAT included.</param>
    /// <param name="paidOn">The payment date.</param>
    /// <param name="method">The payment method.</param>
    /// <param name="reference">The external reference.</param>
    /// <param name="taxRate">The VAT rate of the plan.</param>
    /// <param name="revenueAccountId">The revenue account of the plan or of the settings.</param>
    /// <param name="costCenterId">The cost center of the course.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The accounting identifiers.</returns>
    public Task<AssociationFeeLedgerResult> PostAsync(
        AssociationFeeAssignment assignment,
        string receiptNumber,
        decimal amount,
        DateOnly paidOn,
        string method,
        string? reference,
        decimal taxRate,
        Guid? revenueAccountId,
        Guid? costCenterId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(assignment);
        ArgumentNullException.ThrowIfNull(receiptNumber);
        ArgumentNullException.ThrowIfNull(method);
        return PostCoreAsync(assignment, receiptNumber, amount, paidOn, method, reference, taxRate, revenueAccountId, costCenterId, cancellationToken);
    }

    /// <summary>Removes the collection of a payment and credits its document back. Nothing is committed.</summary>
    /// <param name="payment">The fee payment with its accounting identifiers.</param>
    /// <param name="receiptNumber">The receipt number.</param>
    /// <param name="reversedOn">The date of the credit note.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReverseAsync(AssociationFeePayment payment, string receiptNumber, DateOnly reversedOn, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(payment);
        ArgumentNullException.ThrowIfNull(receiptNumber);
        return ReverseCoreAsync(payment, receiptNumber, reversedOn, cancellationToken);
    }

    private static string LedgerCode(string method) => method switch
    {
        "cash" => "MP01",
        "cheque" => "MP02",
        "bank_transfer" => "MP05",
        _ => "MP08",
    };

    private static decimal NetMatching(decimal gross, decimal taxRate)
    {
        var net = Math.Round(gross * 100m / (100m + taxRate), 2, MidpointRounding.AwayFromZero);
        foreach (var candidate in RoundingSteps.Select(step => net + step))
        {
            if (candidate + Math.Round(candidate * taxRate / 100m, 2, MidpointRounding.AwayFromZero) == gross)
            {
                return candidate;
            }
        }

        throw AssociationErrors.RuleViolation("associations.vat_not_reconcilable", "No net amount gives exactly this amount with the VAT rate of the plan.");
    }

    private async Task<AssociationFeeLedgerResult> PostCoreAsync(
        AssociationFeeAssignment assignment,
        string receiptNumber,
        decimal amount,
        DateOnly paidOn,
        string method,
        string? reference,
        decimal taxRate,
        Guid? revenueAccountId,
        Guid? costCenterId,
        CancellationToken cancellationToken)
    {
        var tenant = tenantProvider.TenantId is { } tenantId ? await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) : null;
        var jurisdiction = string.Equals(tenant?.Country, Invoice.JurisdictionSwitzerland, StringComparison.OrdinalIgnoreCase)
            ? Invoice.JurisdictionSwitzerland
            : Invoice.JurisdictionItaly;
        var code = await currency.CodeAsync(cancellationToken).ConfigureAwait(false);
        var note = "Association receipt " + receiptNumber;
        var invoice = await issuer.IssueNumberedAsync(
            receiptNumber,
            assignment.PayerContactId,
            InvoiceTypes.Standard,
            paidOn,
            code,
            created =>
            {
                created.ExcludeFromSdi();
                created.SetFiscalFlags(jurisdiction, splitPayment: false, reverseCharge: false);

                // The amount received is the amount of the document: no stamp duty is charged on top of it.
                created.SetFiscalOptions(stampDutyApplied: false, stampDutyCharged: false, enasarcoEnabled: false, enasarcoAgentType: null);
                created.SetDueDate(paidOn);
                created.SetNotes(note);
                created.SetPaymentDetails(paymentTermId: null, LedgerCode(method), paymentTerms: null);
            },
            [new InvoiceLineDraft(assignment.Description, 1m, NetMatching(amount, taxRate), taxRate)],
            cancellationToken).ConfigureAwait(false);

        var collection = new InvoicePayment(invoice.Id, amount, paidOn);
        collection.AssignTenant(tenantProvider.TenantId);
        collection.SetDetails(LedgerCode(method), reference, note);
        await payments.AddAsync(collection, cancellationToken).ConfigureAwait(false);
        invoice.ApplyCollected(amount);
        collection.LinkJournalEntry(await paymentJournal.PostAsync(invoice, collection, bankAccountId: null, cancellationToken).ConfigureAwait(false));

        await ReclassifyAsync(invoice, revenueAccountId, costCenterId, cancellationToken).ConfigureAwait(false);
        return new AssociationFeeLedgerResult(invoice.Id, collection.Id);
    }

    private async Task ReclassifyAsync(Invoice invoice, Guid? revenueAccountId, Guid? costCenterId, CancellationToken cancellationToken)
    {
        if (revenueAccountId is not { } account || invoice.TotalNet == 0m)
        {
            return;
        }

        var sales = await defaults.SalesRevenueAsync(cancellationToken).ConfigureAwait(false);
        if (sales == account && costCenterId is null)
        {
            return;
        }

        var description = "Fee revenue: " + invoice.InvoiceNumber;
        _ = await poster.PostAsync(
            new SourcePosting(
                RevenueSource,
                invoice.Id,
                invoice.Date,
                description,
                [
                    new JournalPostingLine { AccountId = sales, DebitAmount = invoice.TotalNet, Description = description },
                    new JournalPostingLine { AccountId = account, CreditAmount = invoice.TotalNet, CostCenterId = costCenterId, Description = description },
                ],
                EntryNumber: SourcePosting.NewEntryNumber("ASC")),
            cancellationToken).ConfigureAwait(false);
    }

    private async Task ReverseCoreAsync(AssociationFeePayment payment, string receiptNumber, DateOnly reversedOn, CancellationToken cancellationToken)
    {
        if (payment.InvoiceId is not { } invoiceId
            || await invoices.GetByIdAsync(invoiceId, cancellationToken).ConfigureAwait(false) is not { } invoice)
        {
            return;
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var reason = "Reversal of association receipt " + receiptNumber;
        if (payment.PaymentId is { } paymentId
            && await payments.GetByIdAsync(paymentId, cancellationToken).ConfigureAwait(false) is { } collection)
        {
            await poster.ReverseSourceAsync(JournalTypes.CustomerPaymentSource, collection.Id, collection.PaidAt, today, reason, cancellationToken).ConfigureAwait(false);
            invoice.ApplyCollected(Math.Max(0m, invoice.TotalPaid - collection.Amount));
            payments.Remove(collection);
        }

        await poster.ReverseSourceAsync(RevenueSource, invoice.Id, invoice.Date, today, reason, cancellationToken).ConfigureAwait(false);

        var items = await lines.ListAsync(invoice.Id, cancellationToken).ConfigureAwait(false);
        var creditNote = await issuer.IssueNumberedAsync(
            CreditNotePrefix + receiptNumber,
            invoice.ContactId,
            InvoiceTypes.CreditNote,
            reversedOn,
            invoice.Currency,
            created =>
            {
                created.ExcludeFromSdi();
                created.SetFiscalFlags(invoice.Jurisdiction, splitPayment: false, reverseCharge: false);
                created.SetDueDate(reversedOn);
                created.SetNotes(reason);
                created.SetSources(quoteId: null, salesOrderId: null, deliveryNoteId: null, proformaId: null, invoice.Id);
            },
            [.. items.Select(i => new InvoiceLineDraft(i.Description, i.Quantity, i.UnitPrice, i.TaxRate, i.DiscountPercentage))],
            cancellationToken).ConfigureAwait(false);

        var credited = Math.Min(invoice.OutstandingAmount, creditNote.AmountDue);
        if (credited > 0m)
        {
            var application = new InvoiceCreditApplication(creditNote.Id, invoice.Id, credited, reversedOn);
            application.AssignTenant(tenantProvider.TenantId);
            await applications.AddAsync(application, cancellationToken).ConfigureAwait(false);
            invoice.ApplyCollected(invoice.TotalPaid + credited);
        }
    }
}
