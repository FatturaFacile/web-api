// <copyright file="RecordTranslationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.LocalizationAdmin;

/// <summary>Finds the translatable records and presents their translations.</summary>
/// <param name="access">The caller.</param>
/// <param name="tenants">The companies.</param>
/// <param name="translations">The translations.</param>
/// <param name="products">The products.</param>
/// <param name="categories">The product categories.</param>
/// <param name="paymentTerms">The payment terms.</param>
/// <param name="units">The units of measure.</param>
public sealed class RecordTranslationStore(
    LocalizationAccess access,
    IRepository<Tenant> tenants,
    IRepository<RecordTranslation> translations,
    IRepository<CatalogProduct> products,
    IRepository<ProductCategory> categories,
    IRepository<PaymentTerm> paymentTerms,
    IRepository<UnitOfMeasure> units)
{
    /// <summary>Refuses an unknown record.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>Whether the record is shared by every company and therefore read only.</returns>
    /// <exception cref="EntityNotFoundException">The record is unknown.</exception>
    public async Task<bool> RequireAsync(string resource, Guid id, CancellationToken cancellationToken)
    {
        var owners = resource switch
        {
            TranslatableResources.Products => (await products.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => r.TenantId),
            TranslatableResources.ProductCategories => (await categories.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => r.TenantId),
            TranslatableResources.PaymentTerms => (await paymentTerms.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => r.TenantId),
            TranslatableResources.UnitsOfMeasure => (await units.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false)).Select(r => r.TenantId),
            _ => [],
        };
        var found = owners.ToList();
        return found.Count > 0 ? found[0] is null : throw EntityNotFoundException.For(resource, id);
    }

    /// <summary>Reads the stored rows of a record.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows.</returns>
    public Task<IReadOnlyList<RecordTranslation>> ListAsync(string resource, Guid id, CancellationToken cancellationToken) =>
        translations.ListAsync(t => t.Resource == resource && t.RecordId == id, cancellationToken);

    /// <summary>Presents the translations of a record over the active locales.</summary>
    /// <param name="resource">The resource.</param>
    /// <param name="id">The record.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view.</returns>
    /// <exception cref="EntityNotFoundException">The company is unknown.</exception>
    public async Task<RecordTranslationsDto> PresentAsync(string resource, Guid id, CancellationToken cancellationToken)
    {
        var tenantId = access.GetTenantId();
        var tenant = await tenants.GetByIdAsync(tenantId, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("Tenant", tenantId);
        var active = tenant.ReadLocaleSettings().ActiveLocales;
        var fields = TranslatableResources.FieldsOf(resource);
        var stored = await ListAsync(resource, id, cancellationToken).ConfigureAwait(false);
        var locales = active.Select(code =>
        {
            var values = fields.ToDictionary(
                field => field,
                field => stored.FirstOrDefault(t => string.Equals(t.Locale, code, StringComparison.Ordinal) && string.Equals(t.Field, field, StringComparison.Ordinal))?.Value,
                StringComparer.Ordinal);
            var filled = values.Values.Count(v => v is not null);
            return new LocaleTranslationDto(code, values, filled, fields.Count, Percent(filled, fields.Count));
        }).ToList();
        return new RecordTranslationsDto(resource, id, fields, active, locales, Percent(locales.Sum(l => l.Filled), fields.Count * active.Count));
    }

    private static int Percent(int filled, int total) => (int)Math.Round(100m * filled / Math.Max(1, total), MidpointRounding.AwayFromZero);
}
