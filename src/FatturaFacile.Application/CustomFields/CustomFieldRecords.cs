// <copyright file="CustomFieldRecords.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CustomFields;

/// <summary>
/// Reads the records that carry custom fields through the repositories of their owning modules, so the tenant and soft
/// delete scopes are the same as on their own screens.
/// </summary>
/// <param name="contacts">The customers.</param>
/// <param name="products">The products.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="search">The custom field filters.</param>
/// <param name="executor">The query executor.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per entity.")]
public sealed class CustomFieldRecords(
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<Quote> quotes,
    IRepository<Invoice> invoices,
    IRepository<DeliveryNote> deliveryNotes,
    CustomFieldListSearch search,
    IQueryExecutor executor)
{
    /// <summary>Finds a record.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The record found.</returns>
    /// <exception cref="EntityNotFoundException">The company has no such record.</exception>
    public async Task<CustomFieldRecord> GetAsync(string entity, Guid id, CancellationToken cancellationToken)
    {
        var found = await ListAsync(entity, [id], cf: null, 1, cancellationToken).ConfigureAwait(false);
        return found.Count > 0 ? found[0] : throw EntityNotFoundException.For(Name(entity), id);
    }

    /// <summary>Lists records in the default order of their module, filtered and sorted by custom fields.</summary>
    /// <param name="entity">The entity.</param>
    /// <param name="ids">The only records wanted, or empty for all.</param>
    /// <param name="cf">The custom field parameters.</param>
    /// <param name="max">The most records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The records.</returns>
    /// <exception cref="EntityNotFoundException">The entity is unknown.</exception>
    public Task<IReadOnlyList<CustomFieldRecord>> ListAsync(
        string entity,
        IReadOnlyList<Guid> ids,
        CustomFieldListQuery? cf,
        int max,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return entity switch
        {
            CustomFieldEntities.Customer => LoadAsync(entity, Only(contacts.Query(), ids).OrderByDescending(c => c.CreatedAt).ThenBy(c => c.Id), cf, max, Map, cancellationToken),
            CustomFieldEntities.Product => LoadAsync(entity, Only(products.Query(), ids).OrderBy(p => p.Sku).ThenBy(p => p.Id), cf, max, Map, cancellationToken),
            CustomFieldEntities.Quote => LoadAsync(entity, Only(quotes.Query(), ids).OrderByDescending(q => q.Date).ThenByDescending(q => q.CreatedAt).ThenBy(q => q.Id), cf, max, Map, cancellationToken),
            CustomFieldEntities.Invoice => LoadAsync(entity, Only(invoices.Query(), ids).OrderByDescending(i => i.Date).ThenByDescending(i => i.CreatedAt).ThenBy(i => i.Id), cf, max, Map, cancellationToken),
            CustomFieldEntities.DeliveryNote => LoadAsync(entity, Only(deliveryNotes.Query(), ids).OrderByDescending(n => n.Date).ThenByDescending(n => n.CreatedAt).ThenBy(n => n.Id), cf, max, Map, cancellationToken),
            _ => throw CustomFieldErrors.EntityNotFound(),
        };
    }

    private static string Name(string entity) => entity switch
    {
        CustomFieldEntities.Customer => nameof(Contact),
        CustomFieldEntities.Product => nameof(CatalogProduct),
        CustomFieldEntities.Quote => nameof(Quote),
        CustomFieldEntities.Invoice => nameof(Invoice),
        _ => nameof(DeliveryNote),
    };

    private static IQueryable<T> Only<T>(IQueryable<T> query, IReadOnlyList<Guid> ids)
        where T : class, IEntity
    {
        if (ids.Count == 0)
        {
            return query;
        }

        var wanted = ids.ToList();
        return query.Where(r => wanted.Contains(r.Id));
    }

    private static string? Date(DateOnly? day) => day?.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private static object Number(decimal value) => CustomFieldScalars.Whole((double)value);

    private static CustomFieldRecord Record(Guid id, bool global, bool locked, params (string Name, object? Value)[] fields) =>
        new(id, global, locked, fields.ToDictionary(f => f.Name, f => f.Value, StringComparer.Ordinal));

    private static CustomFieldRecord Map(Contact c) => Record(
        c.Id,
        global: false,
        locked: false,
        ("type", c.Type),
        ("legal_type", c.LegalType),
        ("country", c.Country),
        ("company_name", c.CompanyName),
        ("first_name", c.FirstName),
        ("last_name", c.LastName),
        ("email", c.Email),
        ("payment_terms_days", (long)c.PaymentTermsDays),
        ("document_language", c.DocumentLanguage));

    private static CustomFieldRecord Map(CatalogProduct p) => Record(
        p.Id,
        p.TenantId is null,
        locked: false,
        ("sku", p.Sku),
        ("name", p.Name),
        ("unit_measure", p.UnitMeasure),
        ("cost_price", Number(p.CostPrice)),
        ("sale_price", Number(p.SalePrice)),
        ("tax_rate", Number(p.TaxRate)));

    private static CustomFieldRecord Map(Quote q) => Record(
        q.Id,
        global: false,
        locked: false,
        ("quote_number", q.QuoteNumber),
        ("date", Date(q.Date)),
        ("valid_until", Date(q.ValidUntil)),
        ("currency", q.Currency),
        ("total_net", Number(q.TotalNet)),
        ("total_tax", Number(q.TotalTax)),
        ("total_gross", Number(q.TotalGross)),
        ("status", q.Status));

    private static CustomFieldRecord Map(Invoice i) => Record(
        i.Id,
        global: false,
        string.Equals(i.Status, InvoiceStatuses.Posted, StringComparison.Ordinal), // Issued invoices are immutable.
        ("invoice_number", i.InvoiceNumber),
        ("invoice_type", i.InvoiceType),
        ("date", Date(i.Date)),
        ("due_date", Date(i.DueDate)),
        ("currency", i.Currency),
        ("total_net", Number(i.TotalNet)),
        ("total_tax", Number(i.TotalTax)),
        ("total_gross", Number(i.TotalGross)),
        ("payment_status", i.PaymentStatus));

    private static CustomFieldRecord Map(DeliveryNote n) => Record(
        n.Id,
        global: false,
        locked: false,
        ("ddt_number", n.DdtNumber),
        ("date", Date(n.Date)),
        ("currency", null), // Delivery notes carry no currency of their own.
        ("packages_count", (long)n.PackagesCount),
        ("gross_weight_kg", n.GrossWeightKg is { } weight ? Number(weight) : null));

    private async Task<IReadOnlyList<CustomFieldRecord>> LoadAsync<T>(
        string entity,
        IQueryable<T> query,
        CustomFieldListQuery? cf,
        int max,
        Func<T, CustomFieldRecord> map,
        CancellationToken cancellationToken)
        where T : class, IEntity
    {
        var filtered = await search.ApplyAsync(entity, query, cf, cancellationToken).ConfigureAwait(false);
        var rows = await executor.ToListAsync(filtered.Take(max), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(map)];
    }
}
