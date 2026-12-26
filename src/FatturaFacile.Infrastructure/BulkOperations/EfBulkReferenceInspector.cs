// <copyright file="EfBulkReferenceInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Data.Common;
using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Domain.BulkOperations;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.BulkOperations;

/// <summary>Searches every mapped table for columns that hold ids of the records.</summary>
/// <param name="context">The database context.</param>
public sealed class EfBulkReferenceInspector(ApplicationDbContext context) : IBulkReferenceInspector
{
    /// <inheritdoc/>
    public Task<IReadOnlyCollection<Guid>> FindReferencedAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(propertySuffixes);
        ArgumentNullException.ThrowIfNull(ids);
        return SearchAsync(target, propertySuffixes, [.. ids], cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> CountReferencesAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(propertySuffixes);
        ArgumentNullException.ThrowIfNull(ids);
        return CountCoreAsync(target, propertySuffixes, [.. ids], tenantId, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<int> RepointAsync(
        Type target,
        IReadOnlyList<string> propertySuffixes,
        IReadOnlyCollection<Guid> ids,
        Guid replacement,
        Guid tenantId,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(target);
        ArgumentNullException.ThrowIfNull(propertySuffixes);
        ArgumentNullException.ThrowIfNull(ids);
        return RepointCoreAsync(target, propertySuffixes, [.. ids], replacement, tenantId, cancellationToken);
    }

    private static IReferenceQuery Query(Type type) => (IReferenceQuery)Activator.CreateInstance(typeof(ReferenceQuery<>).MakeGenericType(type))!;

    private IEnumerable<(Type Type, IProperty Property)> Columns(IReadOnlyList<string> propertySuffixes) =>
        context.Model.GetEntityTypes()
            .Where(t => !t.IsOwned() && !t.HasSharedClrType && t.BaseType is null)
            .SelectMany(t => t.GetProperties()
                .Where(p => (p.ClrType == typeof(Guid) || p.ClrType == typeof(Guid?))
                    && !p.IsPrimaryKey()
                    && propertySuffixes.Any(s => p.Name.EndsWith(s, StringComparison.Ordinal)))
                .Select(p => (t.ClrType, p)));

    /// <summary>Lists the columns a merge moves; the bulk history and the audit trail keep pointing at what they recorded.</summary>
    /// <param name="target">The referenced type.</param>
    /// <param name="propertySuffixes">The endings of the referencing property names.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <returns>The columns with their queries.</returns>
    private IEnumerable<(IReferenceQuery Query, ReferenceColumn Column)> MergeColumns(Type target, IReadOnlyList<string> propertySuffixes, Guid tenantId) =>
        Columns(propertySuffixes)
            .Where(c => !string.Equals(c.Type.Namespace, typeof(BulkOperation).Namespace, StringComparison.Ordinal) && !c.Type.Name.Contains("Audit", StringComparison.Ordinal))
            .Select(c => (Query(c.Type), new ReferenceColumn(
                c.Property.Name,
                c.Property.ClrType == typeof(Guid?),
                context.Model.FindEntityType(c.Type)!.FindProperty("TenantId") is { } tenant ? tenant.ClrType == typeof(Guid?) : null,
                tenantId,
                c.Type == target)));

    private async Task<int> CountCoreAsync(Type target, IReadOnlyList<string> propertySuffixes, List<Guid> ids, Guid tenantId, CancellationToken cancellationToken)
    {
        var total = 0;
        foreach (var (query, column) in MergeColumns(target, propertySuffixes, tenantId).ToList())
        {
            total += await query.CountAsync(context, column, ids, cancellationToken).ConfigureAwait(false);
        }

        return total;
    }

    private async Task<int> RepointCoreAsync(Type target, IReadOnlyList<string> propertySuffixes, List<Guid> ids, Guid replacement, Guid tenantId, CancellationToken cancellationToken)
    {
        var total = 0;
        try
        {
            foreach (var (query, column) in MergeColumns(target, propertySuffixes, tenantId).ToList())
            {
                total += await query.RepointAsync(context, column, ids, replacement, cancellationToken).ConfigureAwait(false);
            }
        }
        catch (DbException)
        {
            // Typically a unique rule: both records own a row that can exist only once.
            throw new ConflictException("bulk_merge_failed", "The merge failed: no change was applied.");
        }

        return total;
    }

    private async Task<IReadOnlyCollection<Guid>> SearchAsync(Type target, IReadOnlyList<string> propertySuffixes, List<Guid> wanted, CancellationToken cancellationToken)
    {
        var found = new HashSet<Guid>();
        foreach (var (type, column) in Columns(propertySuffixes).ToList())
        {
            // Records of the same import that point at each other do not block.
            found.UnionWith(await Query(type).FindAsync(context, column.Name, wanted, type == target, cancellationToken).ConfigureAwait(false));
        }

        return found;
    }
}
