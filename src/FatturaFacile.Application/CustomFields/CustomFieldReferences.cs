// <copyright file="CustomFieldReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Settings.TenantUsers;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomFields;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.CustomFields;

/// <summary>The autocomplete behind the entity reference fields: the five entities and the members of the company.</summary>
/// <param name="contacts">The customers.</param>
/// <param name="products">The products.</param>
/// <param name="quotes">The quotes.</param>
/// <param name="invoices">The invoices.</param>
/// <param name="deliveryNotes">The delivery notes.</param>
/// <param name="memberships">The memberships.</param>
/// <param name="members">The member accounts.</param>
/// <param name="tenant">The company of the request.</param>
/// <param name="executor">The query executor.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One repository per searchable entity.")]
public sealed class CustomFieldReferences(
    IRepository<Contact> contacts,
    IRepository<CatalogProduct> products,
    IRepository<Quote> quotes,
    IRepository<Invoice> invoices,
    IRepository<DeliveryNote> deliveryNotes,
    IRepository<TenantMembership> memberships,
    IMemberDirectory members,
    ITenantProvider tenant,
    IQueryExecutor executor)
{
    /// <summary>The target of the members of the company.</summary>
    public const string UserTarget = "user";

    private const int MaxLimit = 50;

    /// <summary>Gets every target.</summary>
    public static IReadOnlyList<string> Targets { get; } = [.. CustomFieldEntities.All, UserTarget];

    /// <summary>Searches a target by its label.</summary>
    /// <param name="target">A value of <see cref="Targets"/>.</param>
    /// <param name="term">The text to find, or empty.</param>
    /// <param name="limit">The most results, between 1 and 50.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The matches.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The target is unknown.</exception>
    public Task<IReadOnlyList<CustomFieldReferenceDto>> SearchAsync(string target, string term, int limit, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(term);
        var take = Math.Clamp(limit, 1, MaxLimit);
        var needle = term.ToUpperInvariant();
        return target switch
        {
            CustomFieldEntities.Customer => CustomersAsync(needle, take, cancellationToken),
            CustomFieldEntities.Product => ProductsAsync(needle, take, cancellationToken),
            CustomFieldEntities.Quote => QuotesAsync(needle, take, cancellationToken),
            CustomFieldEntities.Invoice => InvoicesAsync(needle, take, cancellationToken),
            CustomFieldEntities.DeliveryNote => DeliveryNotesAsync(needle, take, cancellationToken),
            UserTarget => UsersAsync(term, take, cancellationToken),
            _ => throw CustomFieldErrors.ReferenceTargetNotFound(),
        };
    }

    /// <summary>
    /// Resolves the records the values point to. A reference that is not a record of the company has no entry.
    /// </summary>
    /// <param name="definitions">The definitions of the fields.</param>
    /// <param name="values">The values of one or more records.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The labels by target and value.</returns>
    public Task<IReadOnlyDictionary<(string Target, string Value), string>> LabelsAsync(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> values,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(definitions);
        ArgumentNullException.ThrowIfNull(values);
        return LabelsCoreAsync(definitions, values, cancellationToken);
    }

    private static CustomFieldReferenceDto Option(Guid id, params string?[] parts)
    {
        var label = string.Join(" - ", parts.Where(p => !string.IsNullOrWhiteSpace(p)).Select(p => p!.Trim()));
        return new CustomFieldReferenceDto(id, label.Length > 0 ? label : id.ToString());
    }

    private static string CustomerLabel(Guid id, string? company, string? first, string? last) =>
        (string.IsNullOrWhiteSpace(company) ? Option(id, $"{first} {last}") : Option(id, company)).Label;

    private async Task<IReadOnlyDictionary<(string Target, string Value), string>> LabelsCoreAsync(
        IReadOnlyList<CustomFieldDefinition> definitions,
        IReadOnlyList<IReadOnlyDictionary<string, object?>> values,
        CancellationToken cancellationToken)
    {
        var wanted = new List<(string Target, string Value, Guid Id)>();
        foreach (var definition in definitions.Where(d => string.Equals(d.Type, CustomFieldTypes.EntityReference, StringComparison.Ordinal)))
        {
            var config = CustomFieldJson.ParseObject(definition.ConfigJson);
            var target = config.TryGetProperty("target_entity", out var raw) && raw.ValueKind == JsonValueKind.String ? raw.GetString()! : string.Empty;
            foreach (var record in values)
            {
                if (record.GetValueOrDefault(definition.Key) is string value && Guid.TryParse(value, out var id))
                {
                    wanted.Add((target, value, id));
                }
            }
        }

        var labels = new Dictionary<(string Target, string Value), string>();
        foreach (var group in wanted.GroupBy(w => w.Target, StringComparer.Ordinal))
        {
            var found = await FindAsync(group.Key, [.. group.Select(w => w.Id).Distinct()], cancellationToken).ConfigureAwait(false);
            foreach (var (target, value, id) in group)
            {
                if (found.TryGetValue(id, out var label))
                {
                    labels[(target, value)] = label;
                }
            }
        }

        return labels;
    }

    private async Task<Dictionary<Guid, string>> FindAsync(string target, List<Guid> ids, CancellationToken cancellationToken)
    {
        switch (target)
        {
            case CustomFieldEntities.Customer:
                var customers = await contacts.ListAsync(c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false);
                return customers.ToDictionary(c => c.Id, c => CustomerLabel(c.Id, c.CompanyName, c.FirstName, c.LastName));
            case CustomFieldEntities.Product:
                var items = await products.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false);
                return items.ToDictionary(p => p.Id, p => Option(p.Id, p.Sku, p.Name).Label);
            case CustomFieldEntities.Quote:
                var offers = await quotes.ListAsync(q => ids.Contains(q.Id), cancellationToken).ConfigureAwait(false);
                return offers.ToDictionary(q => q.Id, q => Option(q.Id, q.QuoteNumber).Label);
            case CustomFieldEntities.Invoice:
                var bills = await invoices.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
                return bills.ToDictionary(i => i.Id, i => Option(i.Id, i.InvoiceNumber).Label);
            case CustomFieldEntities.DeliveryNote:
                var notes = await deliveryNotes.ListAsync(n => ids.Contains(n.Id), cancellationToken).ConfigureAwait(false);
                return notes.ToDictionary(n => n.Id, n => Option(n.Id, n.DdtNumber).Label);
            case UserTarget:
                var tenantId = tenant.TenantId ?? Guid.Empty;
                var rows = await memberships.ListAsync(m => m.TenantId == tenantId && ids.Contains(m.UserId), cancellationToken).ConfigureAwait(false);
                var accounts = await members.ListAsync([.. rows.Select(m => m.UserId)], cancellationToken).ConfigureAwait(false);
                return accounts.ToDictionary(a => a.Id, a => Option(a.Id, a.Name).Label);
            default:
                return [];
        }
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    private async Task<IReadOnlyList<CustomFieldReferenceDto>> CustomersAsync(string needle, int take, CancellationToken cancellationToken)
    {
        var query = contacts.Query();
        if (needle.Length > 0)
        {
            query = query.Where(c => (c.CompanyName ?? string.Empty).ToUpper().Contains(needle)
                || (c.FirstName ?? string.Empty).ToUpper().Contains(needle)
                || (c.LastName ?? string.Empty).ToUpper().Contains(needle));
        }

        var rows = await executor.ToListAsync(
            query.OrderBy(c => c.CompanyName).ThenBy(c => c.LastName).ThenBy(c => c.Id).Select(c => new { c.Id, c.CompanyName, c.FirstName, c.LastName }).Take(take),
            cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(c => string.IsNullOrWhiteSpace(c.CompanyName) ? Option(c.Id, $"{c.FirstName} {c.LastName}") : Option(c.Id, c.CompanyName))];
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    private async Task<IReadOnlyList<CustomFieldReferenceDto>> ProductsAsync(string needle, int take, CancellationToken cancellationToken)
    {
        var query = products.Query();
        if (needle.Length > 0)
        {
            query = query.Where(p => p.Sku.ToUpper().Contains(needle) || p.Name.ToUpper().Contains(needle));
        }

        var rows = await executor.ToListAsync(query.OrderBy(p => p.Sku).Select(p => new { p.Id, p.Sku, p.Name }).Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(p => Option(p.Id, p.Sku, p.Name))];
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    private async Task<IReadOnlyList<CustomFieldReferenceDto>> QuotesAsync(string needle, int take, CancellationToken cancellationToken)
    {
        var query = quotes.Query();
        if (needle.Length > 0)
        {
            query = query.Where(q => q.QuoteNumber.ToUpper().Contains(needle));
        }

        var rows = await executor.ToListAsync(query.OrderBy(q => q.QuoteNumber).Select(q => new { q.Id, Number = q.QuoteNumber }).Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(q => Option(q.Id, q.Number))];
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    private async Task<IReadOnlyList<CustomFieldReferenceDto>> InvoicesAsync(string needle, int take, CancellationToken cancellationToken)
    {
        var query = invoices.Query();
        if (needle.Length > 0)
        {
            query = query.Where(i => i.InvoiceNumber.ToUpper().Contains(needle));
        }

        var rows = await executor.ToListAsync(query.OrderBy(i => i.InvoiceNumber).Select(i => new { i.Id, Number = i.InvoiceNumber }).Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(i => Option(i.Id, i.Number))];
    }

    [SuppressMessage("Globalization", "CA1304:Specify CultureInfo", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1311:Specify a culture or use an invariant version", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Globalization", "CA1862:Use the StringComparison method overloads to perform case-insensitive string comparisons", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    [SuppressMessage("Usage", "MA0011:IFormatProvider is missing", Justification = "The expression is translated to SQL UPPER() by EF Core.")]
    private async Task<IReadOnlyList<CustomFieldReferenceDto>> DeliveryNotesAsync(string needle, int take, CancellationToken cancellationToken)
    {
        var query = deliveryNotes.Query();
        if (needle.Length > 0)
        {
            query = query.Where(d => d.DdtNumber.ToUpper().Contains(needle));
        }

        var rows = await executor.ToListAsync(query.OrderBy(d => d.DdtNumber).Select(d => new { d.Id, Number = d.DdtNumber }).Take(take), cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(d => Option(d.Id, d.Number))];
    }

    private async Task<IReadOnlyList<CustomFieldReferenceDto>> UsersAsync(string term, int take, CancellationToken cancellationToken)
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        var rows = await memberships.ListAsync(m => m.TenantId == tenantId, cancellationToken).ConfigureAwait(false);
        var accounts = await members.ListAsync([.. rows.Select(m => m.UserId)], cancellationToken).ConfigureAwait(false);
        return
        [
            .. accounts
                .Where(a => a.Name.Contains(term, StringComparison.OrdinalIgnoreCase) || a.Email.Contains(term, StringComparison.OrdinalIgnoreCase))
                .OrderBy(a => a.Name, StringComparer.OrdinalIgnoreCase)
                .Take(take)
                .Select(a => Option(a.Id, a.Name)),
        ];
    }
}
