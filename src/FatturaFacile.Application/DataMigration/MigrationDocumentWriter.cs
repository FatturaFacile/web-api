// <copyright file="MigrationDocumentWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Payables;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DataMigration;

/// <summary>
/// Writes opening balances (one draft journal), open items and past invoices (drafts that are never posted or sent by the import).
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="accounts">The ledger accounts.</param>
/// <param name="receivables">The receivables.</param>
/// <param name="payables">The payables.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="invoiceLines">The sales invoice lines.</param>
/// <param name="purchases">The purchase invoices.</param>
/// <param name="purchaseLines">The purchase invoice lines.</param>
/// <param name="periods">The fiscal periods.</param>
/// <param name="journals">The journal writer.</param>
/// <param name="currentUser">The caller.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per written table.")]
public sealed class MigrationDocumentWriter(
    IRepository<Contact> contacts,
    IRepository<LedgerAccount> accounts,
    IRepository<ReceivableOpenItem> receivables,
    IRepository<PayableOpenItem> payables,
    IRepository<Invoice> invoices,
    IRepository<InvoiceItem> invoiceLines,
    IRepository<PassiveInvoice> purchases,
    IRepository<PassiveInvoiceLine> purchaseLines,
    FiscalPeriodResolver periods,
    JournalPostingService journals,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string SourceType = "data_migration";

    /// <summary>Writes the rows of one entity.</summary>
    /// <param name="context">The commit.</param>
    /// <param name="entity">The entity.</param>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task WriteAsync(MigrationWriteContext context, string entity, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(context);
        ArgumentNullException.ThrowIfNull(entity);
        ArgumentNullException.ThrowIfNull(rows);
        return entity switch
        {
            MigrationEntities.OpeningGlBalances => OpeningAsync(context, rows, cancellationToken),
            MigrationEntities.OpenArApItems => ForEachAsync(rows, row => OpenItemAsync(context, row, cancellationToken)),
            MigrationEntities.HistoricalInvoices => ForEachAsync(rows, row => InvoiceAsync(context, row, cancellationToken)),
            _ => Task.CompletedTask,
        };
    }

    private static async Task ForEachAsync(IReadOnlyList<MigrationRow> rows, Func<MigrationRow, Task<Guid>> write)
    {
        foreach (var row in rows)
        {
            _ = await MigrationWriteErrors.GuardAsync(row.Index, () => write(row)).ConfigureAwait(false);
        }
    }

    private async Task<Guid> CounterpartyAsync(MigrationWriteContext context, string name, string? taxId, bool supplier, string? country, CancellationToken cancellationToken)
    {
        var identifier = Contact.NormalizeIdentifier(taxId);
        if (context.Contacts.Count == 0)
        {
            foreach (var stored in await contacts.ListAsync(c => c.VatNumber != null || c.UidNumber != null, cancellationToken).ConfigureAwait(false))
            {
                _ = stored.VatNumber is { } vat && context.Contacts.TryAdd(vat, stored.Id);
                _ = stored.UidNumber is { } uid && context.Contacts.TryAdd(uid, stored.Id);
            }
        }

        var key = identifier ?? $"name:{(supplier ? "S" : "C")}:{name.ToUpperInvariant()}";
        if (context.Contacts.TryGetValue(key, out var existing))
        {
            return existing;
        }

        var contact = new Contact(supplier ? ContactTypes.Supplier : ContactTypes.Customer, country ?? "IT");
        contact.SetLegalProfile(contact.LegalType, name, firstName: null, lastName: null);
        if (identifier is not null)
        {
            var swiss = identifier.StartsWith("CHE", StringComparison.Ordinal);
            contact.SetFiscalIdentifiers(swiss ? null : identifier, fiscalCode: null, swiss ? identifier : null, eoriNumber: null);
        }

        await contacts.AddAsync(contact, cancellationToken).ConfigureAwait(false);
        context.Created(MigrationRecordKinds.Contact, contact.Id);
        context.Contacts[key] = contact.Id;
        return contact.Id;
    }

    private async Task<Guid> OpenItemAsync(MigrationWriteContext context, MigrationRow row, CancellationToken cancellationToken)
    {
        var supplier = string.Equals(row.Text("ledger_side"), "AP", StringComparison.Ordinal);
        var currency = row.Text("currency") ?? "EUR";
        var contact = await CounterpartyAsync(context, row.Text("counterparty_name")!, row.Text("counterparty_tax_id"), supplier, string.Equals(currency, "CHF", StringComparison.Ordinal) ? "CH" : null, cancellationToken).ConfigureAwait(false);
        var original = row.Amount("original_amount");
        var open = row.Amount("open_amount");
        Guid id;
        if (supplier)
        {
            var item = new PayableOpenItem(contact, passiveInvoiceId: null);
            item.Describe(contact, PayableSources.Manual, PayableKinds.Invoice, row.Text("document_number")!, row.Date("posting_date")!.Value, row.Date("due_date")!.Value, currency);
            item.ApplyLedger(original, original - open, discount: 0m, open, PayableItemStatuses.Open);
            await payables.AddAsync(item, cancellationToken).ConfigureAwait(false);
            id = item.Id;
            context.Created(MigrationRecordKinds.Payable, id, open);
        }
        else
        {
            var item = new ReceivableOpenItem(contact, invoiceId: null, sequence: 1);
            item.Describe(contact, ReceivableOpenItem.DocumentInvoice, row.Text("document_number"), currency, original, row.Date("posting_date")!.Value, row.Date("due_date")!.Value);
            if (open < original)
            {
                item.ApplyBalance(open, ReceivableStatus.PartiallyPaid, valueDate: null);
            }

            await receivables.AddAsync(item, cancellationToken).ConfigureAwait(false);
            id = item.Id;
            context.Created(MigrationRecordKinds.Receivable, id, open);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        context.Imported[row.Id] = id;
        return id;
    }

    private async Task<Guid> InvoiceAsync(MigrationWriteContext context, MigrationRow row, CancellationToken cancellationToken)
    {
        var purchase = string.Equals(row.Text("direction"), "passive", StringComparison.Ordinal);
        var currency = row.Text("currency") ?? "EUR";
        var country = row.Text("counterparty_country");
        var contact = await CounterpartyAsync(context, row.Text("counterparty_name")!, row.Text("counterparty_vat"), purchase, country, cancellationToken).ConfigureAwait(false);
        var net = row.Amount("total_net");
        var tax = row.Amount("total_tax");
        var gross = row.Amount("total_gross");
        var rate = net > 0m ? Math.Round(tax / net * 100m, 2, MidpointRounding.AwayFromZero) : 0m;
        var description = row.Text("line_description") ?? "Imported invoice line";
        Guid id;
        if (purchase)
        {
            var invoice = new PassiveInvoice(contact, row.Text("invoice_number")!, row.Date("date")!.Value);
            invoice.SetKind(PassiveInvoiceStatuses.InvoiceDocumentType, currency);
            invoice.SetTerms(row.Date("due_date"), exchangeRate: null);
            invoice.SetAmounts(gross, net, tax, splitPaymentTax: 0m, stampDuty: 0m, withholdingTax: 0m);
            var line = new PassiveInvoiceLine(invoice.Id, 1, description, net, net, rate);
            await purchases.AddAsync(invoice, cancellationToken).ConfigureAwait(false);
            await purchaseLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            id = invoice.Id;
            context.Created(MigrationRecordKinds.PassiveInvoice, id);
            context.Created(MigrationRecordKinds.PassiveLine, line.Id);
        }
        else
        {
            var invoice = new Invoice(contact, row.Text("invoice_number")!, InvoiceTypes.Standard, row.Date("date")!.Value, currency);
            invoice.SetDueDate(row.Date("due_date"));
            if (string.Equals(currency, "CHF", StringComparison.Ordinal))
            {
                invoice.SetFiscalFlags(Invoice.JurisdictionSwitzerland, splitPayment: false, reverseCharge: false);
            }

            invoice.SetTotals(net, 0m, net, tax, gross);
            var line = new InvoiceItem(invoice.Id, description, 1m, net, rate);
            line.SetAmounts(0m, net);
            await invoices.AddAsync(invoice, cancellationToken).ConfigureAwait(false);
            await invoiceLines.AddAsync(line, cancellationToken).ConfigureAwait(false);
            id = invoice.Id;
            context.Created(MigrationRecordKinds.Invoice, id);
            context.Created(MigrationRecordKinds.InvoiceLine, line.Id);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        context.Imported[row.Id] = id;
        return id;
    }

    private async Task OpeningAsync(MigrationWriteContext context, IReadOnlyList<MigrationRow> rows, CancellationToken cancellationToken)
    {
        if (rows.Count == 0)
        {
            return;
        }

        var ids = (await accounts.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false))
            .GroupBy(a => a.AccountCode, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(g => g.Key, g => g.First().Id, StringComparer.OrdinalIgnoreCase);
        var date = rows[0].Date("entry_date")!.Value;
        var lines = rows.Select(row => new JournalPostingLine
        {
            AccountId = ids.TryGetValue(row.Text("account_code")!, out var account) ? account : throw MigrationWriteErrors.Row(row.Index, "Unknown account code."),
            DebitAmount = row.Amount("debit_amount"),
            CreditAmount = row.Amount("credit_amount"),
            Currency = row.Text("currency"),
            Description = row.Text("description"),
        }).ToList();

        var posted = await MigrationWriteErrors.GuardAsync(rows[0].Index, async () =>
        {
            var period = await periods.ForDateAsync(date, cancellationToken).ConfigureAwait(false);
            var request = new JournalPostingRequest
            {
                FiscalPeriodId = period.Id,
                PostingDate = date,
                DocumentDate = date,
                EntryNumber = "MIG-OPEN-" + context.Job.Id.ToString("N", CultureInfo.InvariantCulture)[^12..],
                Description = $"Opening Balances Migration ({context.Job.SourceSystem})",
                SourceDocumentType = SourceType,
                SourceDocumentId = context.Job.Id,
                Status = JournalStatuses.Draft,
                Lines = lines,
            };
            return await journals.CreateAndPostAsync(request, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        }).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        context.Created(MigrationRecordKinds.Journal, posted.Entry.Id);
        for (var index = 0; index < posted.Lines.Count; index++)
        {
            context.Created(MigrationRecordKinds.JournalLine, posted.Lines[index].Id);
            context.Imported[rows[index].Id] = posted.Lines[index].Id;
        }
    }
}
