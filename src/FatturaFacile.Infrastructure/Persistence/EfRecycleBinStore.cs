// <copyright file="EfRecycleBinStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Platform.RecycleBin;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.Persistence;

/// <summary>
/// <see cref="IRecycleBinStore"/> over EF Core. Only the soft-delete filter is lifted, and every read is also limited to
/// rows of the active tenant, so that shared (tenant-less) records can never be restored or destroyed.
/// </summary>
/// <param name="context">The context.</param>
/// <param name="tenant">The active tenant.</param>
public sealed class EfRecycleBinStore(ApplicationDbContext context, ITenantProvider tenant) : IRecycleBinStore
{
    private static readonly MethodInfo AnyMethod = typeof(RecycleBinReferenceQuery).GetMethod(nameof(RecycleBinReferenceQuery.AnyAsync))!;

    /// <inheritdoc/>
    public Task<int> CountAsync(string type, CancellationToken cancellationToken) => type switch
    {
        RecycleBinCatalog.Contacts => Trashed<Contact>().CountAsync(cancellationToken),
        RecycleBinCatalog.Products => Trashed<CatalogProduct>().CountAsync(cancellationToken),
        RecycleBinCatalog.Quotes => Trashed<Quote>().CountAsync(cancellationToken),
        RecycleBinCatalog.Invoices => Trashed<Invoice>().CountAsync(cancellationToken),
        _ => throw Unknown(type),
    };

    /// <inheritdoc/>
    public Task<GridPagedResult<RecycleBinEntry>> PageAsync(string type, int page, int perPage, CancellationToken cancellationToken) => type switch
    {
        RecycleBinCatalog.Contacts => PageOfAsync<Contact>(ContactLabel, page, perPage, cancellationToken),
        RecycleBinCatalog.Products => PageOfAsync<CatalogProduct>(p => Label(p.Id, p.Name, p.Sku), page, perPage, cancellationToken),
        RecycleBinCatalog.Quotes => PageOfAsync<Quote>(q => Label(q.Id, q.QuoteNumber), page, perPage, cancellationToken),
        RecycleBinCatalog.Invoices => PageOfAsync<Invoice>(i => Label(i.Id, i.InvoiceNumber), page, perPage, cancellationToken),
        _ => throw Unknown(type),
    };

    /// <inheritdoc/>
    public Task<RecycleBinEntry?> FindAsync(string type, Guid id, CancellationToken cancellationToken) => type switch
    {
        RecycleBinCatalog.Contacts => FindOfAsync<Contact>(id, ContactLabel, cancellationToken),
        RecycleBinCatalog.Products => FindOfAsync<CatalogProduct>(id, p => Label(p.Id, p.Name, p.Sku), cancellationToken),
        RecycleBinCatalog.Quotes => FindOfAsync<Quote>(id, q => Label(q.Id, q.QuoteNumber), cancellationToken),
        RecycleBinCatalog.Invoices => FindOfAsync<Invoice>(id, i => Label(i.Id, i.InvoiceNumber), cancellationToken),
        _ => throw Unknown(type),
    };

    /// <inheritdoc/>
    public Task<bool> RestoreAsync(string type, Guid id, CancellationToken cancellationToken) => type switch
    {
        RecycleBinCatalog.Contacts => RestoreOfAsync<Contact>(id, cancellationToken),
        RecycleBinCatalog.Products => RestoreOfAsync<CatalogProduct>(id, cancellationToken),
        RecycleBinCatalog.Quotes => RestoreOfAsync<Quote>(id, cancellationToken),
        RecycleBinCatalog.Invoices => RestoreOfAsync<Invoice>(id, cancellationToken),
        _ => throw Unknown(type),
    };

    /// <inheritdoc/>
    public Task<bool> IsReferencedAsync(string type, Guid id, CancellationToken cancellationToken) => type switch
    {
        // The listed children are removed together with their parent by the database.
        RecycleBinCatalog.Contacts => ReferencedAsync(typeof(Contact), id, ["ContactId", "CustomerId", "SupplierId"], [typeof(ContactAddress), typeof(ContactPerson), typeof(Domain.Communication.ContactChannelPreference)], cancellationToken),
        RecycleBinCatalog.Products => ReferencedAsync(typeof(CatalogProduct), id, ["ProductId"], [], cancellationToken),
        RecycleBinCatalog.Quotes => ReferencedAsync(typeof(Quote), id, ["QuoteId"], [typeof(QuoteItem), typeof(QuoteApprovalRequest), typeof(QuoteSignatureRequest)], cancellationToken),
        _ => Task.FromResult(true),
    };

    /// <inheritdoc/>
    public Task<bool> PurgeAsync(string type, Guid id, CancellationToken cancellationToken) => type switch
    {
        RecycleBinCatalog.Contacts => PurgeOfAsync<Contact>(id, cancellationToken),
        RecycleBinCatalog.Products => PurgeOfAsync<CatalogProduct>(id, cancellationToken),
        RecycleBinCatalog.Quotes => PurgeOfAsync<Quote>(id, cancellationToken),
        _ => Task.FromResult(false),
    };

    private static ArgumentOutOfRangeException Unknown(string type) => new(nameof(type), type, "Unknown recycle bin type.");

    private static string Label(Guid id, params string?[] candidates) =>
        Array.Find(candidates, c => !string.IsNullOrWhiteSpace(c)) ?? id.ToString("D");

    private static string ContactLabel(Contact contact) => Label(contact.Id, contact.CompanyName, contact.LastName, contact.Email);

    private static IEnumerable<IProperty> References(IEntityType entity, Type target, string[] names)
    {
        var keyed = entity.GetForeignKeys()
            .Where(f => f.PrincipalEntityType.ClrType == target && f.Properties.Count == 1)
            .Select(f => f.Properties[0]);
        var named = entity.GetProperties().Where(p => names.Contains(p.Name, StringComparer.Ordinal));
        return keyed.Union(named).Where(p => p.ClrType == typeof(Guid) || p.ClrType == typeof(Guid?));
    }

    private IQueryable<TEntity> Trashed<TEntity>()
        where TEntity : BaseEnterpriseEntity
    {
        var tenantId = tenant.TenantId ?? Guid.Empty;
        return context.Set<TEntity>()
            .IgnoreQueryFilters([QueryFilterNames.SoftDelete])
            .Where(e => e.DeletedAt != null && EF.Property<Guid?>(e, "TenantId") == tenantId);
    }

    private async Task<GridPagedResult<RecycleBinEntry>> PageOfAsync<TEntity>(Func<TEntity, string> label, int page, int perPage, CancellationToken cancellationToken)
        where TEntity : BaseEnterpriseEntity
    {
        var total = await Trashed<TEntity>().CountAsync(cancellationToken).ConfigureAwait(false);
        var rows = await Trashed<TEntity>()
            .AsNoTracking()
            .OrderByDescending(e => e.DeletedAt)
            .ThenByDescending(e => e.Id)
            .Skip((page - 1) * perPage)
            .Take(perPage)
            .ToListAsync(cancellationToken)
            .ConfigureAwait(false);
        return new GridPagedResult<RecycleBinEntry>([.. rows.Select(e => new RecycleBinEntry(e.Id, label(e), e.DeletedAt))], total, page, perPage);
    }

    private async Task<RecycleBinEntry?> FindOfAsync<TEntity>(Guid id, Func<TEntity, string> label, CancellationToken cancellationToken)
        where TEntity : BaseEnterpriseEntity
    {
        var found = await Trashed<TEntity>().AsNoTracking().FirstOrDefaultAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false);
        return found is null ? null : new RecycleBinEntry(found.Id, label(found), found.DeletedAt);
    }

    private async Task<bool> RestoreOfAsync<TEntity>(Guid id, CancellationToken cancellationToken)
        where TEntity : BaseEnterpriseEntity
    {
        var entity = await Trashed<TEntity>().FirstAsync(e => e.Id == id, cancellationToken).ConfigureAwait(false);
        entity.Restore();
        try
        {
            _ = await context.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            return true;
        }
        catch (DbUpdateException)
        {
            return false;
        }
    }

    [SuppressMessage("Roslynator", "RCS1163:Unused parameter", Justification = "The token is used by the deletion.")]
    private async Task<bool> PurgeOfAsync<TEntity>(Guid id, CancellationToken cancellationToken)
        where TEntity : BaseEnterpriseEntity
    {
        try
        {
            // A bulk delete: a tracked removal would be turned back into a soft delete by the interceptor.
            return await Trashed<TEntity>().Where(e => e.Id == id).ExecuteDeleteAsync(cancellationToken).ConfigureAwait(false) > 0;
        }
        catch (DbException)
        {
            return false;
        }
    }

    private async Task<bool> ReferencedAsync(Type target, Guid id, string[] names, Type[] children, CancellationToken cancellationToken)
    {
        foreach (var entity in context.Model.GetEntityTypes())
        {
            var skipped = entity.IsOwned() || entity.HasSharedClrType || entity.BaseType is not null;
            if (skipped || entity.ClrType == target || children.Contains(entity.ClrType))
            {
                continue;
            }

            foreach (var property in References(entity, target, names))
            {
                var call = (Task<bool>)AnyMethod.MakeGenericMethod(entity.ClrType).Invoke(obj: null, [context, property.Name, property.ClrType == typeof(Guid), id, cancellationToken])!;
                if (await call.ConfigureAwait(false))
                {
                    return true;
                }
            }
        }

        return false;
    }
}
