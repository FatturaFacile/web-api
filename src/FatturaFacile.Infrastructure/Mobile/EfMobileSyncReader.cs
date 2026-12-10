// <copyright file="EfMobileSyncReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Mobile.Sync;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Mobile;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Infrastructure.Persistence;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.Infrastructure.Mobile;

/// <summary>
/// <see cref="IMobileSyncReader"/> over the EF Core context: the tenant filter stays on, the soft-delete filter is lifted so that the
/// deleted records reach the devices. Entities whose module is not migrated yet (products, work orders, appointments, expenses,
/// time entries) have no records.
/// </summary>
/// <param name="context">The context.</param>
public sealed class EfMobileSyncReader(ApplicationDbContext context) : IMobileSyncReader
{
    /// <inheritdoc/>
    public Task<MobileSyncBatch> ReadAsync(MobileSyncQuery query, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(query);
        var userId = query.UserId;
        return query.Entity switch
        {
            MobileSyncCatalog.WorkSites => PageAsync(context.Set<WorkSite>(), query, ProjectWorkSite, cancellationToken),
            MobileSyncCatalog.EmployeeShifts => PageAsync(context.Set<EmployeeShift>().Where(s => s.UserId == userId), query, ProjectShift, cancellationToken),
            MobileSyncCatalog.PayslipDocuments => PageAsync(context.Set<PayslipDocument>().Where(d => d.UserId == userId), query, ProjectDocument, cancellationToken),
            MobileSyncCatalog.Contacts => PageAsync(context.Set<Contact>(), query, ProjectContact, cancellationToken),
            MobileSyncCatalog.Warehouses => PageAsync(context.Set<Warehouse>(), query, ProjectWarehouse, cancellationToken),
            _ => Task.FromResult(MobileSyncBatch.Empty),
        };
    }

    private static DateTime ChangedAt(BaseEnterpriseEntity entity) => entity.UpdatedAt ?? entity.CreatedAt ?? DateTime.UnixEpoch;

    private static Dictionary<string, object?> Common(BaseEnterpriseEntity entity, Guid? tenantId) => new(StringComparer.Ordinal)
    {
        ["id"] = entity.Id,
        ["tenant_id"] = tenantId,
        ["created_at"] = entity.CreatedAt,
        ["updated_at"] = entity.UpdatedAt,
    };

    private static Dictionary<string, object?> ProjectWorkSite(WorkSite site)
    {
        var fields = Common(site, site.TenantId);
        fields["name"] = site.Name;
        fields["latitude"] = site.Latitude;
        fields["longitude"] = site.Longitude;
        fields["radius_meters"] = site.RadiusMeters;
        fields["is_active"] = site.IsActive;
        return fields;
    }

    private static Dictionary<string, object?> ProjectShift(EmployeeShift shift)
    {
        var fields = Common(shift, shift.TenantId);
        fields["user_id"] = shift.UserId;
        fields["work_site_id"] = shift.WorkSiteId;
        fields["starts_at"] = shift.StartsAt;
        fields["ends_at"] = shift.EndsAt;
        fields["shift_type"] = shift.ShiftType;
        fields["notes"] = shift.Notes;
        return fields;
    }

    private static Dictionary<string, object?> ProjectDocument(PayslipDocument document)
    {
        var fields = Common(document, document.TenantId);
        fields["user_id"] = document.UserId;
        fields["document_type"] = document.DocumentType;
        fields["period_year"] = document.PeriodYear;
        fields["period_month"] = document.PeriodMonth;
        fields["title"] = document.Title;
        fields["country"] = document.Country;
        fields["published_at"] = document.PublishedAt;
        fields["read_at"] = document.ReadAt;
        fields["read_device_id"] = document.ReadDeviceId;
        return fields;
    }

    private static Dictionary<string, object?> ProjectContact(Contact contact)
    {
        var fields = Common(contact, contact.TenantId);
        fields["type"] = contact.Type;
        fields["country"] = contact.Country;
        fields["company_name"] = contact.CompanyName;
        fields["first_name"] = contact.FirstName;
        fields["last_name"] = contact.LastName;
        fields["email"] = contact.Email;
        fields["phone"] = contact.Phone;
        fields["vat_number"] = contact.VatNumber;
        fields["fiscal_code"] = contact.FiscalCode;
        return fields;
    }

    private static Dictionary<string, object?> ProjectWarehouse(Warehouse warehouse)
    {
        var fields = Common(warehouse, warehouse.TenantId);
        fields["code"] = warehouse.Code;
        fields["name"] = warehouse.Name;
        fields["warehouse_type"] = warehouse.WarehouseType;
        fields["is_active"] = warehouse.IsActive;
        fields["is_virtual"] = warehouse.IsVirtual;
        fields["city"] = warehouse.City;
        fields["postal_code"] = warehouse.PostalCode;
        fields["country"] = warehouse.Country;
        return fields;
    }

    private static async Task<MobileSyncBatch> PageAsync<TEntity>(
        IQueryable<TEntity> source,
        MobileSyncQuery query,
        Func<TEntity, Dictionary<string, object?>> project,
        CancellationToken cancellationToken)
        where TEntity : BaseEnterpriseEntity
    {
        var scoped = source.IgnoreQueryFilters([QueryFilterNames.SoftDelete]).AsNoTracking();
        if (query.Since is { } since)
        {
            scoped = scoped.Where(e => e.UpdatedAt >= since);
        }

        var wanted = query.Limit + 1;
        List<TEntity> rows;
        if (query.After is null)
        {
            rows = await scoped.OrderBy(e => e.UpdatedAt).ThenBy(e => e.Id).Take(wanted).ToListAsync(cancellationToken).ConfigureAwait(false);
        }
        else
        {
            var changedAt = query.After.UpdatedAt;
            var afterId = query.After.Id;
            var sameInstant = await scoped.Where(e => e.UpdatedAt == changedAt).OrderBy(e => e.Id).ToListAsync(cancellationToken).ConfigureAwait(false);
            var seen = sameInstant.FindIndex(e => e.Id == afterId);
            rows = [.. sameInstant.Skip(seen + 1).Take(wanted)];
            if (rows.Count < wanted)
            {
                var later = await scoped.Where(e => e.UpdatedAt > changedAt).OrderBy(e => e.UpdatedAt).ThenBy(e => e.Id).Take(wanted - rows.Count).ToListAsync(cancellationToken).ConfigureAwait(false);
                rows.AddRange(later);
            }
        }

        var hasMore = rows.Count > query.Limit;
        var page = rows.Take(query.Limit).Select(e => new MobileSyncRow(e.Id, DateTime.SpecifyKind(ChangedAt(e), DateTimeKind.Utc), e.IsDeleted, project(e))).ToList();
        return new MobileSyncBatch(page, hasMore);
    }
}
