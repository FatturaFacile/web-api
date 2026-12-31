// <copyright file="ReportingDatasets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.DataExport;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.DataExport;

/// <summary>The read-only datasets of the reporting feed and of the CSV exports: only these columns leave the application.</summary>
/// <param name="invoices">The issued invoices.</param>
/// <param name="purchases">The received invoices.</param>
/// <param name="payments">The collections.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="executor">The query executor.</param>
public sealed class ReportingDatasets(
    IRepository<Invoice> invoices,
    IRepository<PassiveInvoice> purchases,
    IRepository<InvoicePayment> payments,
    IRepository<Contact> contacts,
    IQueryExecutor executor)
{
    private static readonly string[] InvoiceColumns = ["id", "invoice_number", "invoice_type", "date", "due_date", "contact_id", "currency", "total_net", "total_tax", "total_gross", "total_paid", "payment_status"];

    private static readonly string[] PurchaseColumns = ["id", "invoice_number", "document_type", "date", "due_date", "supplier_id", "currency", "total_net", "total_tax", "total_amount", "total_paid", "payment_status"];

    private static readonly string[] PaymentColumns = ["id", "invoice_id", "amount", "paid_at", "payment_method", "reference"];

    private static readonly string[] ContactColumns = ["id", "type", "company_name", "first_name", "last_name", "email", "phone", "vat_number", "fiscal_code", "country"];

    /// <summary>The columns of a dataset.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <returns>The columns.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dataset does not exist.</exception>
    public static IReadOnlyList<string> Columns(string dataset) => dataset switch
    {
        DataExportDatasets.Invoices => InvoiceColumns,
        DataExportDatasets.Purchases => PurchaseColumns,
        DataExportDatasets.Payments => PaymentColumns,
        DataExportDatasets.Contacts => ContactColumns,
        _ => throw DataExportErrors.UnknownDataset(),
    };

    /// <summary>Counts the rows.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The count.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dataset does not exist.</exception>
    public Task<int> CountAsync(string dataset, DateOnly? from, DateOnly? to, CancellationToken cancellationToken) => dataset switch
    {
        DataExportDatasets.Invoices => executor.CountAsync(Invoices(from, to), cancellationToken),
        DataExportDatasets.Purchases => executor.CountAsync(Purchases(from, to), cancellationToken),
        DataExportDatasets.Payments => executor.CountAsync(Payments(from, to), cancellationToken),
        DataExportDatasets.Contacts => executor.CountAsync(contacts.Query(), cancellationToken),
        _ => throw DataExportErrors.UnknownDataset(),
    };

    /// <summary>Reads a page of rows in identifier order; the cells follow <see cref="Columns"/>.</summary>
    /// <param name="dataset">The dataset.</param>
    /// <param name="from">The first day; contacts have no period.</param>
    /// <param name="to">The last day.</param>
    /// <param name="skip">The rows to skip.</param>
    /// <param name="take">The most rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dataset does not exist.</exception>
    public async Task<IReadOnlyList<object?[]>> RowsAsync(string dataset, DateOnly? from, DateOnly? to, int skip, int take, CancellationToken cancellationToken)
    {
        switch (dataset)
        {
            case DataExportDatasets.Invoices:
                var issued = await executor.ToListAsync(Invoices(from, to).OrderBy(i => i.Id).Skip(skip).Take(take), cancellationToken).ConfigureAwait(false);
                return [.. issued.Select(i => new object?[] { i.Id, i.InvoiceNumber, i.InvoiceType, i.Date, i.DueDate, i.ContactId, i.Currency, i.TotalNet, i.TotalTax, i.TotalGross, i.TotalPaid, i.PaymentStatus })];
            case DataExportDatasets.Purchases:
                var received = await executor.ToListAsync(Purchases(from, to).OrderBy(i => i.Id).Skip(skip).Take(take), cancellationToken).ConfigureAwait(false);
                return [.. received.Select(i => new object?[] { i.Id, i.InvoiceNumber, i.DocumentType, i.Date, i.DueDate, i.SupplierId, i.Currency, i.TotalNet, i.TotalTax, i.TotalAmount, i.TotalPaid, i.PaymentStatus })];
            case DataExportDatasets.Payments:
                var collected = await executor.ToListAsync(Payments(from, to).OrderBy(p => p.Id).Skip(skip).Take(take), cancellationToken).ConfigureAwait(false);
                return [.. collected.Select(p => new object?[] { p.Id, p.InvoiceId, p.Amount, p.PaidAt, p.PaymentMethod, p.Reference })];
            case DataExportDatasets.Contacts:
                var people = await executor.ToListAsync(contacts.Query().OrderBy(c => c.Id).Skip(skip).Take(take), cancellationToken).ConfigureAwait(false);
                return [.. people.Select(c => new object?[] { c.Id, c.Type, c.CompanyName, c.FirstName, c.LastName, c.Email, c.Phone, c.VatNumber, c.FiscalCode, c.Country })];
            default:
                throw DataExportErrors.UnknownDataset();
        }
    }

    private IQueryable<Invoice> Invoices(DateOnly? from, DateOnly? to) =>
        invoices.Query().Where(i => (from == null || i.Date >= from) && (to == null || i.Date <= to));

    private IQueryable<PassiveInvoice> Purchases(DateOnly? from, DateOnly? to) =>
        purchases.Query().Where(i => (from == null || i.Date >= from) && (to == null || i.Date <= to));

    private IQueryable<InvoicePayment> Payments(DateOnly? from, DateOnly? to) =>
        payments.Query().Where(p => (from == null || p.PaidAt >= from) && (to == null || p.PaidAt <= to));
}
