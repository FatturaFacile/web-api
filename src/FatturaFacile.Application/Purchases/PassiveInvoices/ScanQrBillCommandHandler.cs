// <copyright file="ScanQrBillCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.Approvals;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// Handles <see cref="ScanQrBillCommand"/> (Laravel "PurchasesController::scanQrBill"): the bill is read, a bill that breaks
/// the standard is refused (422, code "invalid_qr_bill"), a bill already recorded is returned as a duplicate, and any other is
/// recorded as an unpaid received document of its creditor (created as a supplier when unknown) and booked in the general
/// ledger (<see cref="PassiveInvoiceJournalPoster"/>).
/// </summary>
/// <param name="invoices">The document repository.</param>
/// <param name="contacts">The contact repository.</param>
/// <param name="hashes">The hash lookup.</param>
/// <param name="calendar">The company calendar.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="journal">The ledger entry of the document.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="approvals">Sets the approval state of the new document.</param>
public sealed class ScanQrBillCommandHandler(
    IRepository<PassiveInvoice> invoices,
    IRepository<Contact> contacts,
    IPassiveInvoiceHashLookup hashes,
    ITenantCalendar calendar,
    ITenantProvider tenants,
    IPassiveInvoiceJournalPoster journal,
    IUnitOfWork unitOfWork,
    SupplierInvoiceApprovalFlagger approvals)
    : IRequestHandler<ScanQrBillCommand, QrBillScanResult>
{
    private const string DefaultCreditorCountry = "CH";
    private const int ReferenceFallbackLength = 16;

    /// <inheritdoc/>
    public Task<QrBillScanResult> Handle(ScanQrBillCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static string Truncate(string name) => name.Length > Contact.CompanyNameMaxLength ? name[..Contact.CompanyNameMaxLength] : name;

    private static string CountryOf(string? country)
    {
        var upper = country?.ToUpperInvariant();
        return upper is { Length: 2 } && upper.All(char.IsAsciiLetterUpper) ? upper : DefaultCreditorCountry;
    }

    private static QrBillScanDto Describe(Guid id, ParsedQrBill bill, string creditor, bool duplicate) => new(
        id,
        creditor,
        bill.Iban,
        bill.IsQrIban,
        bill.ReferenceType,
        bill.Reference ?? string.Empty,
        bill.Reference ?? string.Empty,
        bill.Amount ?? 0m,
        bill.Currency,
        duplicate);

    private async Task<QrBillScanResult> HandleCoreAsync(ScanQrBillCommand command, CancellationToken cancellationToken)
    {
        var bill = SwissQrBillParser.Parse(command.QrPayload!);
        if (!bill.Valid)
        {
            throw new BusinessRuleViolationException(
                SwissQrBillParser.InvalidPayloadCode,
                $"The payload breaks the Swiss QR-bill specification: {string.Join(", ", bill.Errors)}.",
                new Dictionary<string, object?>(StringComparer.Ordinal) { ["errors"] = bill.Errors });
        }

        var creditor = Truncate(bill.CreditorName!);
        var amount = bill.Amount ?? 0m;
        var reference = bill.Reference ?? string.Empty;
        var hash = PassiveInvoiceReceiver.Sha256(string.Join(
            '|',
            bill.Iban,
            bill.ReferenceType,
            reference,
            amount.ToString("F2", CultureInfo.InvariantCulture),
            bill.Currency,
            creditor,
            bill.Message ?? string.Empty));

        var existing = await hashes.FindAsync(hash, cancellationToken).ConfigureAwait(false);
        if (existing is not null)
        {
            return new QrBillScanResult(Describe(existing.Id, bill, creditor, duplicate: true), Created: false);
        }

        var supplier = await FindOrCreateSupplierAsync(bill, creditor, cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var totalTax = command.TotalTax is { } tax ? Math.Round(tax, 2, MidpointRounding.AwayFromZero) : 0m;
        var invoice = new PassiveInvoice(supplier.Id, "QR-" + (reference.Length > 0 ? reference : hash[..ReferenceFallbackLength].ToUpperInvariant()), today);
        invoice.AssignTenant(tenants.TenantId);
        invoice.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, bill.Currency);
        invoice.SetTerms(dueDate: null, command.ExchangeRate);
        invoice.SetAmounts(amount, Math.Round(amount - totalTax, 2, MidpointRounding.AwayFromZero), totalTax, splitPaymentTax: 0m, stampDuty: 0m, withholdingTax: 0m);
        invoice.SetSource(hash, sdiFileName: null, xmlPayload: null, command.QrPayload);
        await approvals.FlagAsync(invoice, cancellationToken).ConfigureAwait(false);
        await invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);
        if (await journal.PostAsync(invoice, [], cancellationToken).ConfigureAwait(false) is { } entryId)
        {
            invoice.LinkJournalEntry(entryId);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new QrBillScanResult(Describe(invoice.Id, bill, creditor, duplicate: false), Created: true);
    }

    private async Task<Contact> FindOrCreateSupplierAsync(ParsedQrBill bill, string creditor, CancellationToken cancellationToken)
    {
        var existing = (await contacts.ListAsync(c => c.CompanyName == creditor, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return existing;
        }

        var supplier = new Contact(ContactTypes.Supplier, CountryOf(bill.CreditorCountry));
        supplier.SetLegalProfile(legalType: null, creditor, firstName: null, lastName: null);
        supplier.SetBanking(iban: null, bill.IsQrIban ? bill.Iban : null);
        await contacts.AddAsync(supplier, cancellationToken).ConfigureAwait(false);
        return supplier;
    }
}
