// <copyright file="PartnerMerger.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Linq.Expressions;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.MasterData;
using FatturaFacile.Domain.Primitives;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.MasterData;

/// <summary>
/// Merges partners in one transaction: references move to the survivor, its blank and chosen fields are filled and the
/// absorbed partners are archived (never deleted).
/// </summary>
/// <param name="records">The partner records.</param>
/// <param name="references">The references.</param>
/// <param name="companies">The company scope.</param>
/// <param name="user">The caller.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PartnerMerger(
    PartnerRecords records,
    IPartnerReferenceStore references,
    ICompanyBranchProvider companies,
    ICurrentUserService user,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Merges.</summary>
    /// <param name="survivorId">The kept partner.</param>
    /// <param name="absorbedIds">The partners to archive.</param>
    /// <param name="choices">Field to the partner whose value is kept.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One record per absorbed partner.</returns>
    public Task<IReadOnlyList<PartnerMergeAudit>> MergeAsync(
        Guid survivorId,
        IReadOnlyList<Guid> absorbedIds,
        IReadOnlyDictionary<string, Guid>? choices,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(absorbedIds);
        return MergeCoreAsync(survivorId, [.. absorbedIds], choices ?? new Dictionary<string, Guid>(StringComparer.Ordinal), cancellationToken);
    }

    /// <summary>The repository lists are untracked, so each row is loaded again to have its changes saved.</summary>
    /// <typeparam name="TEntity">The entity.</typeparam>
    /// <param name="repository">The repository.</param>
    /// <param name="predicate">The filter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked rows.</returns>
    private static async Task<List<TEntity>> TrackedAsync<TEntity>(
        IRepository<TEntity> repository,
        Expression<Func<TEntity, bool>> predicate,
        CancellationToken cancellationToken)
        where TEntity : class, IEntity
    {
        var tracked = new List<TEntity>();
        foreach (var row in await repository.ListAsync(predicate, cancellationToken).ConfigureAwait(false))
        {
            var entity = await repository.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false);
            if (entity is not null)
            {
                tracked.Add(entity);
            }
        }

        return tracked;
    }

    private static string CombineTypes(string survivor, string absorbed)
    {
        var client = ContactTypes.ClientSide.Contains(survivor, StringComparer.Ordinal) || ContactTypes.ClientSide.Contains(absorbed, StringComparer.Ordinal);
        var supplier = ContactTypes.SupplierSide.Contains(survivor, StringComparer.Ordinal) || ContactTypes.SupplierSide.Contains(absorbed, StringComparer.Ordinal);
        var single = string.Equals(survivor, ContactTypes.Lead, StringComparison.Ordinal) ? absorbed : survivor;
        return client && supplier ? ContactTypes.Both : single;
    }

    private async Task<IReadOnlyList<PartnerMergeAudit>> MergeCoreAsync(
        Guid survivorId,
        List<Guid> absorbedIds,
        IReadOnlyDictionary<string, Guid> choices,
        CancellationToken cancellationToken)
    {
        var transaction = await unitOfWork.BeginTransactionAsync(cancellationToken).ConfigureAwait(false);
        await using (transaction.ConfigureAwait(false))
        {
            var ids = absorbedIds.Append(survivorId).ToList();
            var found = (await TrackedAsync(records.Contacts, c => ids.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
            if (found.Count != ids.Count)
            {
                throw MdmErrors.PartnerNotFound("partner_ids");
            }

            foreach (var (field, partner) in choices)
            {
                if (!PartnerFields.Names.Contains(field, StringComparer.Ordinal) || !found.ContainsKey(partner))
                {
                    throw MdmErrors.FieldResolutionInvalid($"field_resolutions.{field}");
                }
            }

            var survivor = found[survivorId];
            var absorbed = absorbedIds.ConvertAll(id => found[id]);
            var (values, outcomes) = FieldMerge.Plan(survivor, absorbed, choices);
            var merged = new List<PartnerMergeAudit>();
            foreach (var partner in absorbed)
            {
                merged.Add(await AbsorbAsync(survivor, partner, outcomes[partner.Id], cancellationToken).ConfigureAwait(false));
            }

            PartnerFields.Write(survivor, values);
            await ResolveCandidatesAsync(survivorId, absorbedIds, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            await transaction.CommitAsync(cancellationToken).ConfigureAwait(false);
            return merged;
        }
    }

    private async Task<PartnerMergeAudit> AbsorbAsync(
        Contact survivor,
        Contact absorbed,
        Dictionary<string, FieldResolutionDto> outcome,
        CancellationToken cancellationToken)
    {
        var snapshot = PartnerFields.Read(absorbed).ToDictionary(p => p.Key, p => PartnerFields.Mask(p.Key, p.Value), StringComparer.Ordinal);
        await DemoteDefaultsAsync(survivor.Id, absorbed.Id, cancellationToken).ConfigureAwait(false);
        var survivorSupplier = await SupplierOfAsync(survivor.Id, cancellationToken).ConfigureAwait(false);
        var absorbedSupplier = await SupplierOfAsync(absorbed.Id, cancellationToken).ConfigureAwait(false);
        var result = await references.RepointAsync(
            new PartnerRepointRequest(survivor.Id, absorbed.Id, survivorSupplier?.Id, absorbedSupplier?.Id, companies.AllowedCompanyIds),
            cancellationToken).ConfigureAwait(false);

        if (absorbedSupplier is not null)
        {
            if (survivorSupplier is null)
            {
                absorbedSupplier.SetContact(survivor.Id);
            }
            else
            {
                absorbedSupplier.MarkDeleted(clock.UtcNow, user.UserId);
            }
        }

        await MoveHierarchyAsync(survivor, absorbed, cancellationToken).ConfigureAwait(false);
        survivor.ChangeType(CombineTypes(survivor.Type, absorbed.Type));
        absorbed.MarkDeleted(clock.UtcNow, user.UserId);

        var moved = PartnerReferenceKinds.Total(result.Moved);
        var record = new PartnerMergeAudit
        {
            SurvivorPartnerId = survivor.Id,
            AbsorbedPartnerId = absorbed.Id,
            Snapshot = MdmJson.Write(snapshot),
            FieldResolutionMap = MdmJson.Write(outcome),
            ReassignedInvoices = moved.Invoices,
            ReassignedOrders = moved.Orders,
            ReassignedLedgerEntries = moved.LedgerEntries,
            RelationsSummary = MdmJson.Write(new RelationsSummaryDto(
                PartnerReferenceKinds.ByColumn(result.Moved),
                PartnerReferenceKinds.ByColumn(result.Retained),
                moved.Other + moved.Contacts + moved.Addresses)),
            ExecutedByUserId = user.UserId,
        };
        await records.Audits.AddAsync(record, cancellationToken).ConfigureAwait(false);

        // Saved per partner so that the next one sees the rows already moved when it checks the unique values.
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return record;
    }

    private async Task<Supplier?> SupplierOfAsync(Guid contactId, CancellationToken cancellationToken)
    {
        var rows = await TrackedAsync(records.Suppliers, s => s.ContactId == contactId, cancellationToken).ConfigureAwait(false);
        return rows.Count > 0 ? rows[0] : null;
    }

    private async Task DemoteDefaultsAsync(Guid survivorId, Guid absorbedId, CancellationToken cancellationToken)
    {
        var rows = await TrackedAsync(records.Addresses, a => (a.ContactId == survivorId || a.ContactId == absorbedId) && a.IsDefault, cancellationToken).ConfigureAwait(false);
        var taken = rows.Where(a => a.ContactId == survivorId).Select(a => a.Type).ToHashSet(StringComparer.Ordinal);
        foreach (var address in rows.Where(a => a.ContactId == absorbedId && taken.Contains(a.Type)))
        {
            address.SetDefault(isDefault: false);
        }

        var primaries = await TrackedAsync(records.Persons, p => (p.ContactId == survivorId || p.ContactId == absorbedId) && p.IsPrimary, cancellationToken).ConfigureAwait(false);
        if (primaries.Exists(p => p.ContactId == survivorId))
        {
            foreach (var person in primaries.Where(p => p.ContactId == absorbedId))
            {
                person.SetPrimary(isPrimary: false);
            }
        }
    }

    private async Task MoveHierarchyAsync(Contact survivor, Contact absorbed, CancellationToken cancellationToken)
    {
        if (survivor.ParentId == absorbed.Id)
        {
            var parent = absorbed.ParentId == survivor.Id ? null : absorbed.ParentId;
            survivor.SetParent(parent, parent is null ? null : absorbed.HierarchyType);
        }

        var children = await TrackedAsync(records.Contacts, c => c.ParentId == absorbed.Id && c.Id != survivor.Id, cancellationToken).ConfigureAwait(false);
        foreach (var child in children)
        {
            child.SetParent(survivor.Id, child.HierarchyType);
        }
    }

    private async Task ResolveCandidatesAsync(Guid survivorId, List<Guid> absorbedIds, CancellationToken cancellationToken)
    {
        var rows = await TrackedAsync(
            records.Candidates,
            c => c.ResolutionAction == MdmVocabulary.Pending
                && (absorbedIds.Contains(c.ExistingPartnerId) || (c.OtherPartnerId != null && absorbedIds.Contains(c.OtherPartnerId.Value))),
            cancellationToken).ConfigureAwait(false);
        foreach (var candidate in rows)
        {
            var merged = candidate.ExistingPartnerId == survivorId || candidate.OtherPartnerId == survivorId;
            candidate.ResolutionAction = merged ? MdmVocabulary.Merge : MdmVocabulary.Discard;
            candidate.ResolvedByUserId = user.UserId;
            candidate.ResolvedAt = clock.UtcNow;
        }
    }
}
