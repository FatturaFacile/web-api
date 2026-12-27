// <copyright file="PlatformDataSources.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.PlatformScalability;

/// <summary>The datasets: contacts, products and issued invoices of the active tenant.</summary>
/// <param name="contacts">The contacts.</param>
/// <param name="products">The products.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="executor">The query executor.</param>
/// <param name="tenants">The active tenant.</param>
[SuppressMessage("Performance", "CA1862:Use the StringComparison method overloads", Justification = "Lower casing is translated by both database engines.")]
[SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "Translated to SQL.")]
[SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "Translated to SQL.")]
[SuppressMessage("Performance", "MA0011:IFormatProvider is missing", Justification = "Translated to SQL.")]
public sealed class PlatformDataSources(IRepository<Contact> contacts, IRepository<CatalogProduct> products, IRepository<Invoice> invoices, IQueryExecutor executor, ITenantProvider tenants)
{
    private readonly Dictionary<string, PlatformDataSource> _sources = new PlatformDataSource[] { ContactSource(contacts, executor), ProductSource(products, executor, tenants), InvoiceSource(invoices, executor) }
        .ToDictionary(s => s.Key, StringComparer.Ordinal);

    /// <summary>Gets the keys of the datasets.</summary>
    public static IReadOnlyList<string> Keys { get; } = ["contacts", "products", "invoices"];

    /// <summary>Gets every dataset.</summary>
    public IReadOnlyCollection<PlatformDataSource> All => _sources.Values;

    /// <summary>Gets a dataset.</summary>
    /// <param name="key">The key.</param>
    /// <returns>The dataset.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The dataset does not exist.</exception>
    public PlatformDataSource Get(string key) => _sources.TryGetValue(key, out var source) ? source : throw PlatformScaleErrors.UnknownResource();

    private static PlatformDataSourceOf<Contact> ContactSource(IRepository<Contact> contacts, IQueryExecutor executor) => new(
        executor,
        f =>
        {
            var query = contacts.Query();
            foreach (var (column, value) in f.Filter ?? new Dictionary<string, string>(StringComparer.Ordinal))
            {
                query = column switch
                {
                    "type" => query.Where(c => c.Type == value),
                    "country" => query.Where(c => c.Country == value),
                    _ => query,
                };
            }

            if (Term(f) is { } term)
            {
                query = query.Where(c => (c.CompanyName ?? string.Empty).ToLower().Contains(term)
                    || (c.LastName ?? string.Empty).ToLower().Contains(term)
                    || (c.Email ?? string.Empty).ToLower().Contains(term)
                    || (c.VatNumber ?? string.Empty).ToLower().Contains(term));
            }

            if (StartOf(f.From) is { } from)
            {
                query = query.Where(c => c.CreatedAt >= from);
            }

            if (StartOf(f.To?.AddDays(1)) is { } until)
            {
                query = query.Where(c => c.CreatedAt < until);
            }

            return query;
        },
        [
            ("id", c => c.Id), ("type", c => c.Type), ("company_name", c => c.CompanyName), ("first_name", c => c.FirstName), ("last_name", c => c.LastName),
            ("email", c => c.Email), ("phone", c => c.Phone), ("vat_number", c => c.VatNumber), ("fiscal_code", c => c.FiscalCode), ("country", c => c.Country),
            ("created_at", c => c.CreatedAt),
        ],
        new Dictionary<string, Func<IQueryable<Contact>, bool, IOrderedQueryable<Contact>>>(StringComparer.Ordinal)
        {
            ["company_name"] = (q, d) => d ? q.OrderByDescending(c => c.CompanyName) : q.OrderBy(c => c.CompanyName),
            ["last_name"] = (q, d) => d ? q.OrderByDescending(c => c.LastName) : q.OrderBy(c => c.LastName),
            ["email"] = (q, d) => d ? q.OrderByDescending(c => c.Email) : q.OrderBy(c => c.Email),
            ["created_at"] = (q, d) => d ? q.OrderByDescending(c => c.CreatedAt) : q.OrderBy(c => c.CreatedAt),
        })
    {
        Key = "contacts",
        Module = "crm",
        Filterable = ["type", "country"],
        Searchable = ["company_name", "last_name", "email", "vat_number"],
        DefaultSort = "created_at",
    };

    private static PlatformDataSourceOf<CatalogProduct> ProductSource(IRepository<CatalogProduct> products, IQueryExecutor executor, ITenantProvider tenants) => new(
        executor,
        f =>
        {
            var tenant = tenants.TenantId;
            var query = products.Query().Where(p => p.TenantId == tenant);
            foreach (var (column, value) in f.Filter ?? new Dictionary<string, string>(StringComparer.Ordinal))
            {
                if (string.Equals(column, "is_active", StringComparison.Ordinal))
                {
                    var active = string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.Ordinal);
                    query = query.Where(p => p.IsActive == active);
                }
                else if (string.Equals(column, "category_id", StringComparison.Ordinal))
                {
                    var category = Guid.TryParse(value, out var id) ? id : Guid.Empty;
                    query = query.Where(p => p.CategoryId == category);
                }
            }

            if (Term(f) is { } term)
            {
                query = query.Where(p => p.Sku.ToLower().Contains(term) || p.Name.ToLower().Contains(term) || (p.Barcode ?? string.Empty).ToLower().Contains(term));
            }

            if (StartOf(f.From) is { } from)
            {
                query = query.Where(p => p.CreatedAt >= from);
            }

            if (StartOf(f.To?.AddDays(1)) is { } until)
            {
                query = query.Where(p => p.CreatedAt < until);
            }

            return query;
        },
        [
            ("id", p => p.Id), ("sku", p => p.Sku), ("barcode", p => p.Barcode), ("name", p => p.Name), ("unit_measure", p => p.UnitMeasure),
            ("cost_price", p => p.CostPrice), ("sale_price", p => p.SalePrice), ("tax_rate", p => p.TaxRate), ("is_active", p => p.IsActive), ("created_at", p => p.CreatedAt),
        ],
        new Dictionary<string, Func<IQueryable<CatalogProduct>, bool, IOrderedQueryable<CatalogProduct>>>(StringComparer.Ordinal)
        {
            ["sku"] = (q, d) => d ? q.OrderByDescending(p => p.Sku) : q.OrderBy(p => p.Sku),
            ["name"] = (q, d) => d ? q.OrderByDescending(p => p.Name) : q.OrderBy(p => p.Name),

            // SQLite cannot order by decimal: order by the floating value.
            ["sale_price"] = (q, d) => d ? q.OrderByDescending(p => (double)p.SalePrice) : q.OrderBy(p => (double)p.SalePrice),
            ["created_at"] = (q, d) => d ? q.OrderByDescending(p => p.CreatedAt) : q.OrderBy(p => p.CreatedAt),
        })
    {
        Key = "products",
        Module = "inventory",
        Filterable = ["is_active", "category_id"],
        Searchable = ["sku", "name", "barcode"],
        DefaultSort = "created_at",
    };

    private static PlatformDataSourceOf<Invoice> InvoiceSource(IRepository<Invoice> invoices, IQueryExecutor executor) => new(
        executor,
        f =>
        {
            var query = invoices.Query();
            foreach (var (column, value) in f.Filter ?? new Dictionary<string, string>(StringComparer.Ordinal))
            {
                if (string.Equals(column, "status", StringComparison.Ordinal))
                {
                    query = query.Where(i => i.Status == value);
                }
                else if (string.Equals(column, "payment_status", StringComparison.Ordinal))
                {
                    query = query.Where(i => i.PaymentStatus == value);
                }
                else if (string.Equals(column, "contact_id", StringComparison.Ordinal))
                {
                    var contact = Guid.TryParse(value, out var id) ? id : Guid.Empty;
                    query = query.Where(i => i.ContactId == contact);
                }
            }

            if (Term(f) is { } term)
            {
                query = query.Where(i => i.InvoiceNumber.ToLower().Contains(term));
            }

            if (f.From is { } from)
            {
                query = query.Where(i => i.Date >= from);
            }

            if (f.To is { } to)
            {
                query = query.Where(i => i.Date <= to);
            }

            return query;
        },
        [
            ("id", i => i.Id), ("invoice_number", i => i.InvoiceNumber), ("date", i => i.Date), ("due_date", i => i.DueDate), ("contact_id", i => i.ContactId),
            ("status", i => i.Status), ("payment_status", i => i.PaymentStatus), ("currency", i => i.Currency), ("total_net", i => i.TotalNet),
            ("total_tax", i => i.TotalTax), ("total_gross", i => i.TotalGross), ("created_at", i => i.CreatedAt),
        ],
        new Dictionary<string, Func<IQueryable<Invoice>, bool, IOrderedQueryable<Invoice>>>(StringComparer.Ordinal)
        {
            ["date"] = (q, d) => d ? q.OrderByDescending(i => i.Date) : q.OrderBy(i => i.Date),
            ["invoice_number"] = (q, d) => d ? q.OrderByDescending(i => i.InvoiceNumber) : q.OrderBy(i => i.InvoiceNumber),
            ["total_gross"] = (q, d) => d ? q.OrderByDescending(i => (double)i.TotalGross) : q.OrderBy(i => (double)i.TotalGross),
            ["created_at"] = (q, d) => d ? q.OrderByDescending(i => i.CreatedAt) : q.OrderBy(i => i.CreatedAt),
        })
    {
        Key = "invoices",
        Module = "invoicing",
        Filterable = ["status", "payment_status", "contact_id"],
        Searchable = ["invoice_number"],
        DefaultSort = "date",
    };

    private static string? Term(DataFilter filter) => string.IsNullOrWhiteSpace(filter.Search) ? null : filter.Search.Trim().ToLowerInvariant();

    private static DateTime? StartOf(DateOnly? day) => day?.ToDateTime(TimeOnly.MinValue, DateTimeKind.Utc);
}
