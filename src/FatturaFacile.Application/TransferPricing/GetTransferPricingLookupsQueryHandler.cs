// <copyright file="GetTransferPricingLookupsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Ledger.Consolidation;
using FatturaFacile.Domain.Controlling;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="GetTransferPricingLookupsQuery"/>.</summary>
/// <param name="groups">The consolidation groups (read only).</param>
/// <param name="members">The group members (read only).</param>
/// <param name="costCenters">The analytical cost centers.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="directory">The names of the entities.</param>
/// <param name="executor">The query executor.</param>
public sealed class GetTransferPricingLookupsQueryHandler(
    IRepository<ConsolidationGroup> groups,
    IRepository<ConsolidationMember> members,
    IRepository<ControllingCostCenter> costCenters,
    IRepository<Contact> contacts,
    ConsolidationTenantDirectory directory,
    IQueryExecutor executor)
    : IRequestHandler<GetTransferPricingLookupsQuery, TransferPricingLookupsDto>
{
    private const int ContactLimit = 500;

    /// <inheritdoc/>
    public Task<TransferPricingLookupsDto> Handle(GetTransferPricingLookupsQuery request, CancellationToken cancellationToken) =>
        HandleCoreAsync(cancellationToken);

    private async Task<TransferPricingLookupsDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var centers = await costCenters.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var customers = await executor.ToListAsync(
            contacts.Query()
                .Where(c => c.Type == ContactTypes.Customer || c.Type == ContactTypes.Client || c.Type == ContactTypes.Both)
                .OrderBy(c => c.CompanyName).ThenBy(c => c.LastName)
                .Take(ContactLimit),
            cancellationToken).ConfigureAwait(false);
        return new TransferPricingLookupsDto
        {
            Entities = await EntitiesAsync(cancellationToken).ConfigureAwait(false),
            CostCenters = [.. centers.OrderBy(c => c.Code, StringComparer.Ordinal).Select(c => new TransferPricingCostCenterDto(c.Id, c.Code, c.Name))],
            Contacts = [.. customers.Select(c => new TransferPricingContactDto(c.Id, c.DisplayName)).OrderBy(c => c.Name, StringComparer.OrdinalIgnoreCase)],
        };
    }

    /// <summary>The entities of the groups of the active tenant, the tenant first; the tenant alone when it has no group.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entities.</returns>
    private async Task<IReadOnlyList<TransferPricingEntityDto>> EntitiesAsync(CancellationToken cancellationToken)
    {
        var own = directory.ActiveTenantId!.Value;
        var all = await groups.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var rows = await members.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        var names = await directory.NamesAsync([.. rows.Select(m => m.MemberTenantId).Append(own).Distinct()], cancellationToken).ConfigureAwait(false);
        List<TransferPricingEntityDto> entities =
        [
            .. all.OrderBy(g => g.Name, StringComparer.OrdinalIgnoreCase).SelectMany(group => rows
                .Where(m => m.GroupId == group.Id)
                .Select(m => m.MemberTenantId)
                .Prepend(own)
                .Distinct()
                .Select(id => new TransferPricingEntityDto(id, names.GetValueOrDefault(id) ?? id.ToString(), group.Id, group.Name))),
        ];
        if (!entities.Exists(e => e.TenantId == own))
        {
            entities.Add(new TransferPricingEntityDto(own, names.GetValueOrDefault(own) ?? own.ToString(), GroupId: null, GroupName: null));
        }

        return entities;
    }
}
