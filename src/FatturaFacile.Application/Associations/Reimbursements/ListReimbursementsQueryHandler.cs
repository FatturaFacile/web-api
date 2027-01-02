// <copyright file="ListReimbursementsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Iam.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Reimbursements;

/// <summary>Lists reimbursements with their proofs and the names of the people.</summary>
/// <param name="gate">The capability gate.</param>
/// <param name="reimbursements">The reimbursements.</param>
/// <param name="attachments">The proofs.</param>
/// <param name="members">The registry.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="grid">The grid.</param>
/// <param name="protector">The protector of personal data.</param>
public sealed class ListReimbursementsQueryHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationReimbursement> reimbursements,
    IRepository<AssociationReimbursementAttachment> attachments,
    IRepository<AssociationMember> members,
    IRepository<Contact> contacts,
    IGridQuery grid,
    ISecretProtector protector)
    : IRequestHandler<ListReimbursementsQuery, GridResult<ReimbursementDto>>
{
    /// <inheritdoc/>
    public Task<GridResult<ReimbursementDto>> Handle(ListReimbursementsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    /// <summary>The name the grid sorts and filters on is the one the screen shows.</summary>
    private GridColumnMap<AssociationReimbursement> Columns()
    {
        var people = members.Query();
        var cards = contacts.Query();
        return new GridColumnMap<AssociationReimbursement>()
            .Add("member_name", r => cards
                .Where(c => people.Any(m => m.Id == r.MemberId && m.ContactId == c.Id))
                .Select(c => (c.FirstName ?? string.Empty) + " " + (c.LastName ?? c.CompanyName ?? string.Empty))
                .FirstOrDefault())
            .Add("member_id", r => r.MemberId)
            .Add("kind", r => r.Kind)
            .Add("incurred_on", r => r.IncurredOn)
            .Add("description", r => r.Description)
            .Add("amount", r => r.Amount)
            .Add("status", r => r.Status);
    }

    private async Task<GridResult<ReimbursementDto>> HandleCoreAsync(ListReimbursementsQuery request, CancellationToken cancellationToken)
    {
        await gate.RequireReadAsync(cancellationToken).ConfigureAwait(false);
        var source = reimbursements.Query();
        if (request.Year is { } year and >= 1900 and <= 2200)
        {
            var from = new DateOnly(year, 1, 1);
            var to = new DateOnly(year, 12, 31);
            source = source.Where(r => r.IncurredOn >= from && r.IncurredOn <= to);
        }

        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            source = source.Where(r => r.Status == request.Status);
        }

        if (request.MemberId is { } member)
        {
            source = source.Where(r => r.MemberId == member);
        }

        if (request.CampaignId is { } campaign)
        {
            source = source.Where(r => r.CampaignId == campaign);
        }

        if (request.ProjectId is { } project)
        {
            source = source.Where(r => r.ProjectId == project);
        }

        var result = await grid.ExecuteAsync(
            source.OrderByDescending(r => r.IncurredOn).ThenBy(r => r.Id),
            Columns(),
            request.Grid,
            page => page,
            cancellationToken).ConfigureAwait(false);
        if (result.IsValues)
        {
            return result.Map(r => ReimbursementMapping.ToDto(r, protector));
        }

        var rows = result.Page!.Items;
        var ids = rows.Select(r => r.Id).ToList();
        var memberIds = rows.Select(r => r.MemberId).Distinct().ToList();
        var proofs = (await attachments.ListAsync(a => ids.Contains(a.ReimbursementId), cancellationToken).ConfigureAwait(false))
            .ToLookup(a => a.ReimbursementId);
        var people = await members.ListAsync(m => memberIds.Contains(m.Id), cancellationToken).ConfigureAwait(false);
        var contactIds = people.Select(m => m.ContactId).ToList();
        var cards = (await contacts.ListAsync(c => contactIds.Contains(c.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(c => c.Id);
        var byId = people.ToDictionary(m => m.Id, m => new ReimbursementMemberDto(
            m.Id,
            cards.TryGetValue(m.ContactId, out var card) ? new ReimbursementContactDto(card.FirstName, card.LastName, card.CompanyName) : null));
        return result.Map(r => ReimbursementMapping.ToDto(r, protector) with
        {
            Attachments = [.. proofs[r.Id].OrderBy(a => a.CreatedAt).Select(ReimbursementMapping.ToDto)],
            Member = byId.GetValueOrDefault(r.MemberId),
        });
    }
}
