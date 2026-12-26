// <copyright file="EfBulkReferenceInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BulkOperations;
using FatturaFacile.Infrastructure.Persistence;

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

    private async Task<IReadOnlyCollection<Guid>> SearchAsync(Type target, IReadOnlyList<string> propertySuffixes, List<Guid> wanted, CancellationToken cancellationToken)
    {
        var found = new HashSet<Guid>();
        foreach (var type in context.Model.GetEntityTypes().Where(t => !t.IsOwned() && !t.HasSharedClrType && t.BaseType is null))
        {
            var columns = type.GetProperties().Where(p =>
                (p.ClrType == typeof(Guid) || p.ClrType == typeof(Guid?))
                && !p.IsPrimaryKey()
                && propertySuffixes.Any(s => p.Name.EndsWith(s, StringComparison.Ordinal)));
            foreach (var column in columns)
            {
                // Records of the same import that point at each other do not block.
                var query = (IReferenceQuery)Activator.CreateInstance(typeof(ReferenceQuery<>).MakeGenericType(type.ClrType))!;
                found.UnionWith(await query.FindAsync(context, column.Name, wanted, type.ClrType == target, cancellationToken).ConfigureAwait(false));
            }
        }

        return found;
    }
}
