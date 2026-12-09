// <copyright file="KnowledgeDocumentSource.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.AiCognitive.Copilot;

/// <summary>
/// Reads the documents of the knowledge index of the current tenant from the ERP (Laravel "VectorIndexService::documents"): customers and
/// suppliers, sales invoices and quotes, plus the fiscal rules. Support tickets are not indexed because that module is not migrated yet.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="invoices">The sales invoices.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="queryExecutor">The query executor.</param>
public sealed class KnowledgeDocumentSource(
    IRepository<Contact> contacts,
    IRepository<Invoice> invoices,
    IRepository<Quote> quotes,
    IQueryExecutor queryExecutor)
{
    /// <summary>The most contacts indexed.</summary>
    public const int MaxContacts = 5000;

    /// <summary>The most invoices indexed, the newest first.</summary>
    public const int MaxInvoices = 5000;

    /// <summary>The most quotes indexed, the newest first.</summary>
    public const int MaxQuotes = 2000;

    /// <summary>Loads the documents of the tenant.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public async Task<IReadOnlyList<KnowledgeDocument>> LoadAsync(CancellationToken cancellationToken)
    {
        var documents = new List<KnowledgeDocument>();
        var people = await queryExecutor
            .ToListAsync(
                contacts.Query().OrderBy(c => c.Id).Take(MaxContacts).Select(c => new { c.Id, c.Type, c.CompanyName, c.FirstName, c.LastName, c.Country }),
                cancellationToken)
            .ConfigureAwait(false);
        documents.AddRange(people.Select(c => new KnowledgeDocument(
            "contact",
            c.Id.ToString("D"),
            $"Contact {c.Type}: {c.CompanyName} {c.FirstName} {c.LastName}, country {c.Country}".Trim(),
            "/contacts/" + c.Id.ToString("D"))));

        var bills = await queryExecutor
            .ToListAsync(
                invoices.Query().OrderByDescending(i => i.Date).ThenBy(i => i.Id).Take(MaxInvoices)
                    .Select(i => new { i.Id, i.InvoiceNumber, i.Date, i.DueDate, i.TotalGross, i.Currency, i.PaymentStatus, i.Notes }),
                cancellationToken)
            .ConfigureAwait(false);
        documents.AddRange(bills.Select(i => new KnowledgeDocument(
            "invoice",
            i.Id.ToString("D"),
            $"Invoice {i.InvoiceNumber} of {Day(i.Date)}, due {Day(i.DueDate)}, total {Amount(i.TotalGross)} {i.Currency}, status {i.PaymentStatus}. {i.Notes}",
            "/invoices/" + i.Id.ToString("D"))));

        var offers = await queryExecutor
            .ToListAsync(
                quotes.Query().OrderByDescending(q => q.Date).ThenBy(q => q.Id).Take(MaxQuotes)
                    .Select(q => new { q.Id, q.QuoteNumber, q.Date, q.Currency, q.TotalGross, q.Status }),
                cancellationToken)
            .ConfigureAwait(false);
        documents.AddRange(offers.Select(q => new KnowledgeDocument(
            "quote",
            q.Id.ToString("D"),
            $"Quote {q.QuoteNumber} of {Day(q.Date)}, total {Amount(q.TotalGross)} {q.Currency}, status {q.Status}.",
            "/quotes/" + q.Id.ToString("D"))));

        documents.AddRange(KnowledgeRules.All.Select(rule => new KnowledgeDocument(KnowledgeRules.SourceType, rule.Key, rule.Value, Route: null)));
        return documents;
    }

    private static string Day(DateOnly? date) => date?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture) ?? string.Empty;

    private static string Amount(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);
}
