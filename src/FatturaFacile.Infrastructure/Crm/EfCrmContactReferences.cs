// <copyright file="EfCrmContactReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using System.Reflection;
using FatturaFacile.Application.Crm.Merges;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.Crm;

/// <summary>
/// Finds the references to a contact in the persistence model, so that the tables of every module are covered without a
/// hand-kept list: foreign keys to contacts and the identifier columns named after a contact, customer or supplier.
/// </summary>
/// <param name="context">The database context.</param>
public sealed class EfCrmContactReferences(ApplicationDbContext context) : ICrmContactReferences
{
    private static readonly string[] Suffixes = ["ContactId", "CustomerId", "SupplierId"];

    // Records of these areas are evidence: they are never rewritten.
    private static readonly string[] Frozen = [".AuditLedger.", ".Privacy.", ".Sdi."];

    private static readonly MethodInfo MoveMethod = typeof(EfCrmContactReferences).GetMethod(nameof(MoveColumnAsync))!;

    /// <inheritdoc/>
    public async Task<CrmContactReferenceMoves> MoveAsync(Guid fromContactId, Guid toContactId, CancellationToken cancellationToken)
    {
        var repointed = new Dictionary<string, int>(StringComparer.Ordinal);
        var retained = new Dictionary<string, int>(StringComparer.Ordinal);
        foreach (var (type, property) in References(context.Model))
        {
            var method = MoveMethod.MakeGenericMethod(type.ClrType, property.ClrType);
            int moved;
            int kept;
            try
            {
                var task = (Task<(int Moved, int Kept)>)method.Invoke(this, [property.Name, fromContactId, toContactId, cancellationToken])!;
                (moved, kept) = await task.ConfigureAwait(false);
            }
            catch (DbException exception)
            {
                // A unique index refuses the move: the whole merge is rolled back.
                throw new ConflictException("crm_merge_blocked", $"The contacts cannot be merged: {type.GetTableName()} already holds a record of both ({exception.GetType().Name}).");
            }

            var name = $"{type.GetTableName()}.{property.GetColumnName()}";
            if (moved > 0)
            {
                repointed[name] = moved;
            }

            if (kept > 0)
            {
                retained[name] = kept;
            }
        }

        var activities = await context.Set<CrmActivity>()
            .Where(a => a.RelatedType == CrmRelatedTypes.Contact && a.RelatedId == fromContactId)
            .ExecuteUpdateAsync(s => s.SetProperty(a => a.RelatedId, toContactId), cancellationToken)
            .ConfigureAwait(false);
        if (activities > 0)
        {
            repointed["crm_activities.related_id"] = activities;
        }

        return new CrmContactReferenceMoves(repointed, retained);
    }

    /// <summary>Repoints one identifier column; public only so that it can be closed over the entity and key types.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <typeparam name="TKey">The type of the column.</typeparam>
    /// <param name="property">The property.</param>
    /// <param name="from">The contact given up.</param>
    /// <param name="to">The contact that remains.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows moved and the rows kept.</returns>
    public async Task<(int Moved, int Kept)> MoveColumnAsync<TEntity, TKey>(string property, Guid from, Guid to, CancellationToken cancellationToken)
        where TEntity : class
    {
        var source = (TKey)(object)from;
        var target = (TKey)(object)to;
        var rows = context.Set<TEntity>().IgnoreQueryFilters().Where(e => EF.Property<TKey>(e, property)!.Equals(source));
        var kept = 0;
        if (typeof(TEntity) == typeof(Invoice))
        {
            // An issued invoice keeps the party it was issued to.
            kept = await rows.CountAsync(e => EF.Property<string>(e, nameof(Invoice.Status)) != InvoiceStatuses.Draft, cancellationToken).ConfigureAwait(false);
            rows = rows.Where(e => EF.Property<string>(e, nameof(Invoice.Status)) == InvoiceStatuses.Draft);
        }

        var moved = await rows.ExecuteUpdateAsync(s => s.SetProperty(e => EF.Property<TKey>(e, property), target), cancellationToken).ConfigureAwait(false);
        return (moved, kept);
    }

    private static IEnumerable<(IEntityType Type, IProperty Property)> References(IModel model)
    {
        var contact = model.FindEntityType(typeof(Contact))!;
        foreach (var type in model.GetEntityTypes())
        {
            if (IsExcluded(type, contact))
            {
                continue;
            }

            foreach (var property in type.GetProperties().Where(p => RefersTo(p, contact)))
            {
                yield return (type, property);
            }
        }
    }

    private static bool IsExcluded(IEntityType type, IEntityType contact)
    {
        var unmapped = type.IsOwned() || type.GetTableName() is null || type.HasSharedClrType;
        var kept = type == contact || type.ClrType == typeof(CrmContactMerge);
        return unmapped || kept || Array.Exists(Frozen, area => type.ClrType.FullName!.Contains(area, StringComparison.Ordinal));
    }

    private static bool RefersTo(IProperty property, IEntityType contact)
    {
        var identifier = !property.IsPrimaryKey() && (property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?));
        var keys = property.GetContainingForeignKeys().ToList();
        var named = keys.Count > 0
            ? keys.Exists(k => k.PrincipalEntityType == contact)
            : Array.Exists(Suffixes, suffix => property.Name.EndsWith(suffix, StringComparison.Ordinal));
        return identifier && named;
    }
}
