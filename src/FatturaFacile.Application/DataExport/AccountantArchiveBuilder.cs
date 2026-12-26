// <copyright file="AccountantArchiveBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.IO.Compression;
using System.Text;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.Sdi;

namespace FatturaFacile.Application.DataExport;

/// <summary>
/// ZIP for the accountant: the FatturaPA files of a period, issued and received, with a CSV index. A document without a
/// stored XML stays in the index as "xml_missing", so the gap is visible.
/// </summary>
/// <param name="invoices">The issued invoices.</param>
/// <param name="metadata">The SDI files of the issued invoices.</param>
/// <param name="purchases">The received invoices.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="executor">The query executor.</param>
public sealed class AccountantArchiveBuilder(
    IRepository<Invoice> invoices,
    IRepository<SdiInvoiceMetadata> metadata,
    IRepository<PassiveInvoice> purchases,
    IRepository<Contact> contacts,
    IQueryExecutor executor)
{
    /// <summary>The most documents of one archive.</summary>
    public const int MaxDocuments = 20_000;

    private static readonly string[] IndexHeader = ["direction", "document_number", "document_date", "counterparty", "vat_number", "document_type", "total", "currency", "file", "status"];

    /// <summary>Builds the archive of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The archive.</returns>
    /// <exception cref="Domain.Exceptions.BusinessRuleViolationException">There are too many documents.</exception>
    public async Task<DataExportFile> BuildAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var issued = invoices.Query().Where(i => i.Date >= from && i.Date <= to && i.InvoiceType != InvoiceTypes.Proforma);
        var received = purchases.Query().Where(i => i.Date >= from && i.Date <= to);
        var count = await executor.CountAsync(issued, cancellationToken).ConfigureAwait(false)
            + await executor.CountAsync(received, cancellationToken).ConfigureAwait(false);
        if (count > MaxDocuments)
        {
            throw DataExportErrors.TooLarge();
        }

        var sales = await executor.ToListAsync(issued.OrderBy(i => i.Date).ThenBy(i => i.Id), cancellationToken).ConfigureAwait(false);
        var bills = await executor.ToListAsync(received.OrderBy(i => i.Date).ThenBy(i => i.Id), cancellationToken).ConfigureAwait(false);
        var saleIds = issued.Select(i => i.Id);
        var files = await executor
            .ToListAsync(metadata.Query().Where(m => m.XmlContent != null && saleIds.Contains(m.InvoiceId)), cancellationToken)
            .ConfigureAwait(false);
        var sdi = files.GroupBy(m => m.InvoiceId).ToDictionary(g => g.Key, g => g.First());
        var contactIds = sales.Select(i => i.ContactId).Concat(bills.Select(i => i.SupplierId)).Distinct().ToList();
        var people = (await executor.ToListAsync(contacts.Query().Where(c => contactIds.Contains(c.Id)), cancellationToken).ConfigureAwait(false))
            .ToDictionary(c => c.Id);

        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var index = new List<object?[]>(count);
        var buffer = new MemoryStream();
        await using (buffer.ConfigureAwait(false))
        {
            var zip = new ZipArchive(buffer, ZipArchiveMode.Create, leaveOpen: true);
            await using (zip.ConfigureAwait(false))
            {
                foreach (var invoice in sales)
                {
                    var stored = sdi.GetValueOrDefault(invoice.Id);
                    var file = stored is null ? null : Unique(names, "issued/", stored.FileName ?? invoice.InvoiceNumber);
                    await AddAsync(zip, file, stored?.XmlContent, cancellationToken).ConfigureAwait(false);
                    var contact = people.GetValueOrDefault(invoice.ContactId);
                    index.Add(["issued", invoice.InvoiceNumber, invoice.Date, contact?.DisplayName, contact?.VatNumber, invoice.InvoiceType, invoice.TotalGross, invoice.Currency, file, Status(file)]);
                }

                foreach (var bill in bills)
                {
                    var file = bill.XmlPayload is null ? null : Unique(names, "received/", bill.SdiFileName ?? bill.Id.ToString("D"));
                    await AddAsync(zip, file, bill.XmlPayload, cancellationToken).ConfigureAwait(false);
                    var contact = people.GetValueOrDefault(bill.SupplierId);
                    index.Add(["received", bill.InvoiceNumber, bill.Date, contact?.DisplayName, contact?.VatNumber, bill.DocumentType, bill.TotalAmount, bill.Currency, file, Status(file)]);
                }

                var entry = zip.CreateEntry("index.csv");
                var stream = await entry.OpenAsync(cancellationToken).ConfigureAwait(false);
                await using (stream.ConfigureAwait(false))
                {
                    await stream.WriteAsync(DataExportCsv.Write(IndexHeader, index), cancellationToken).ConfigureAwait(false);
                }
            }

            return new DataExportFile(string.Create(CultureInfo.InvariantCulture, $"documents-{from:yyyy-MM-dd}-{to:yyyy-MM-dd}.zip"), "application/zip", buffer.ToArray(), index.Count);
        }
    }

    private static string Status(string? file) => file is null ? "xml_missing" : "included";

    private static string Unique(HashSet<string> names, string folder, string name)
    {
        var last = name.Replace('\\', '/').Split('/')[^1];
        var safe = new string([.. last.Select(c => char.IsAsciiLetterOrDigit(c) || c is '.' or '_' or '-' ? c : '_')]);
        var extension = safe.EndsWith(".p7m", StringComparison.OrdinalIgnoreCase) ? ".p7m" : ".xml";
        var stem = safe.EndsWith(extension, StringComparison.OrdinalIgnoreCase) ? safe[..^extension.Length] : safe;
        var candidate = folder + stem + extension;
        var copy = 2;
        while (!names.Add(candidate))
        {
            candidate = string.Create(CultureInfo.InvariantCulture, $"{folder}{stem}_{copy++}{extension}");
        }

        return candidate;
    }

    private static async Task AddAsync(ZipArchive zip, string? file, string? xml, CancellationToken cancellationToken)
    {
        if (file is null || xml is null)
        {
            return;
        }

        var stream = await zip.CreateEntry(file).OpenAsync(cancellationToken).ConfigureAwait(false);
        await using (stream.ConfigureAwait(false))
        {
            await stream.WriteAsync(Encoding.UTF8.GetBytes(xml), cancellationToken).ConfigureAwait(false);
        }
    }
}
