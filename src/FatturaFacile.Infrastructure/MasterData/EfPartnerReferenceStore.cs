// <copyright file="EfPartnerReferenceStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.RegularExpressions;
using FatturaFacile.Application.MasterData;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace FatturaFacile.Infrastructure.MasterData;

/// <summary>
/// Finds the partner references in the whole model by column name. Rows are matched by identifier value, so a column
/// that names something else is never changed.
/// </summary>
/// <param name="context">The database.</param>
public sealed partial class EfPartnerReferenceStore(ApplicationDbContext context) : IPartnerReferenceStore
{
    private static readonly Type[] OwnTables = [typeof(Contact), typeof(DuplicateCandidate), typeof(PartnerMergeAudit)];

    [GeneratedRegex("(Contact|Customer|Supplier|Vendor|Partner|Client|Debtor|Creditor|Payer|Payee|Buyer|Seller|Consignee|Counterparty|Party)Id$", RegexOptions.CultureInvariant | RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PartnerProperty { get; }

    /// <inheritdoc/>
    public Task<IReadOnlyList<PartnerReferenceCount>> CountAsync(IReadOnlyList<Guid> partnerIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(partnerIds);
        return CountCoreAsync(partnerIds, cancellationToken);
    }

    /// <inheritdoc/>
    public Task<PartnerRepointResult> RepointAsync(PartnerRepointRequest request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RepointCoreAsync(request, cancellationToken);
    }

    private static IEnumerable<(Guid From, Guid To)> Replacements(PartnerColumn column, PartnerRepointRequest request)
    {
        var bothSuppliers = request.AbsorbedSupplierId is not null && request.SurvivorSupplierId is not null;
        if (column.Property.GetContainingForeignKeys().Any(k => k.PrincipalEntityType.ClrType == typeof(Supplier)))
        {
            if (bothSuppliers)
            {
                yield return (request.AbsorbedSupplierId!.Value, request.SurvivorSupplierId!.Value);
            }

            yield break;
        }

        var namesSupplier = column.Property.Name.EndsWith("SupplierId", StringComparison.Ordinal)
            || column.Property.Name.EndsWith("VendorId", StringComparison.Ordinal);

        // Without a supplier profile of its own the survivor takes over the absorbed one, whose identifier stays valid.
        if (!(namesSupplier && request.SurvivorSupplierId is null && request.AbsorbedSupplierId == request.AbsorbedId))
        {
            yield return (request.AbsorbedId, namesSupplier ? request.SurvivorSupplierId ?? request.SurvivorId : request.SurvivorId);
        }

        if (bothSuppliers && request.AbsorbedSupplierId != request.AbsorbedId)
        {
            yield return (request.AbsorbedSupplierId!.Value, request.SurvivorSupplierId!.Value);
        }
    }

    private static bool IsReferencing(IEntityType entity)
    {
        var root = entity.BaseType is null && !entity.IsOwned() && !entity.HasSharedClrType;
        var stored = entity.GetTableName() is not null && entity.FindPrimaryKey() is not null;
        return root && stored && !OwnTables.Contains(entity.ClrType);
    }

    private static bool IsReference(IEntityType entity, IProperty property)
    {
        var identifier = property.ClrType == typeof(Guid) || property.ClrType == typeof(Guid?);
        var supplierLink = entity.ClrType == typeof(Supplier) && string.Equals(property.Name, nameof(Supplier.ContactId), StringComparison.Ordinal);
        return identifier && !supplierLink && !property.IsShadowProperty() && PartnerProperty.IsMatch(property.Name);
    }

    private static PartnerColumn Column(IEntityType entity, IProperty property) =>
        (PartnerColumn)Activator.CreateInstance(typeof(PartnerColumn<>).MakeGenericType(entity.ClrType), entity, property)!;

    private async Task<IReadOnlyList<PartnerReferenceCount>> CountCoreAsync(IReadOnlyList<Guid> partnerIds, CancellationToken cancellationToken)
    {
        var result = new List<PartnerReferenceCount>();
        foreach (var column in Columns())
        {
            var counts = await column.CountAsync(context, partnerIds, cancellationToken).ConfigureAwait(false);
            result.AddRange(counts.Select(c => new PartnerReferenceCount(c.Key, column.Table, column.Column, c.Value)));
        }

        return result;
    }

    private async Task<PartnerRepointResult> RepointCoreAsync(PartnerRepointRequest request, CancellationToken cancellationToken)
    {
        var moved = new List<PartnerReferenceCount>();
        var retained = new List<PartnerReferenceCount>();
        foreach (var column in Columns())
        {
            foreach (var (from, to) in Replacements(column, request))
            {
                var (done, kept) = await column.MoveAsync(context, from, to, request, cancellationToken).ConfigureAwait(false);
                if (done > 0)
                {
                    moved.Add(new PartnerReferenceCount(request.AbsorbedId, column.Table, column.Column, done));
                }

                if (kept > 0)
                {
                    retained.Add(new PartnerReferenceCount(request.AbsorbedId, column.Table, column.Column, kept));
                }
            }
        }

        return new PartnerRepointResult(moved, retained);
    }

    private IEnumerable<PartnerColumn> Columns() =>
        context.Model.GetEntityTypes()
            .Where(IsReferencing)
            .SelectMany(e => e.GetProperties().Where(p => IsReference(e, p)).Select(p => Column(e, p)))
            .OrderBy(c => c.Table, StringComparer.Ordinal);
}
