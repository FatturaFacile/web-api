// <copyright file="AddCrmCampaignMembersCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Application.Crm.Segments;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Campaigns;

/// <summary>Handles <see cref="AddCrmCampaignMembersCommand"/>.</summary>
/// <param name="campaigns">The campaigns.</param>
/// <param name="segments">The segments.</param>
/// <param name="audience">The audience.</param>
/// <param name="evaluator">The segment evaluator.</param>
/// <param name="references">The references.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddCrmCampaignMembersCommandHandler(
    IRepository<CrmCampaign> campaigns,
    IRepository<CrmSegment> segments,
    CrmCampaignAudience audience,
    CrmSegmentEvaluator evaluator,
    CrmReferences references,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddCrmCampaignMembersCommand, CrmCampaignMembersAddedDto>
{
    /// <inheritdoc/>
    public Task<CrmCampaignMembersAddedDto> Handle(AddCrmCampaignMembersCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmCampaignMembersAddedDto> HandleCoreAsync(AddCrmCampaignMembersCommand request, CancellationToken cancellationToken)
    {
        var id = request.CampaignId;
        if (!await campaigns.AnyAsync(c => c.Id == id, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(CrmCampaign), id);
        }

        IReadOnlyList<Guid> contactIds = request.ContactId is { } contact ? [contact] : [];
        IReadOnlyList<Guid> leadIds = request.LeadId is { } lead ? [lead] : [];
        if (request.SegmentId is { } segmentId)
        {
            var segment = await segments.GetByIdAsync(segmentId, cancellationToken).ConfigureAwait(false) ?? throw CrmReferences.Unknown("segment_id");
            var matched = await evaluator.MemberIdsAsync(segment, cancellationToken).ConfigureAwait(false);
            if (string.Equals(segment.Entity, CrmSegmentEntities.Leads, StringComparison.Ordinal))
            {
                leadIds = matched;
            }
            else
            {
                contactIds = matched;
            }
        }
        else
        {
            await references.EnsureContactAsync(request.ContactId, "contact_id", cancellationToken).ConfigureAwait(false);
            await references.EnsureLeadAsync(request.LeadId, "lead_id", cancellationToken).ConfigureAwait(false);
        }

        var (added, rows) = await audience.AddAsync(id, contactIds, leadIds, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        var single = request.SegmentId is null ? (await audience.PresentAsync(rows, cancellationToken).ConfigureAwait(false))[0] : null;
        return new CrmCampaignMembersAddedDto(added, rows.Count - added, single);
    }
}
