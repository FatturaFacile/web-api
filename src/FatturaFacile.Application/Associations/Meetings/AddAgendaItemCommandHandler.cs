// <copyright file="AddAgendaItemCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Handles <see cref="AddAgendaItemCommand"/>.</summary>
/// <param name="gate">The gate.</param>
/// <param name="meetings">The meetings.</param>
/// <param name="items">The agenda.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class AddAgendaItemCommandHandler(
    AssociationCapabilityGate gate,
    IRepository<AssociationMeeting> meetings,
    IRepository<AssociationMeetingAgendaItem> items,
    IUnitOfWork unitOfWork)
    : IRequestHandler<AddAgendaItemCommand, AgendaItemDto>
{
    /// <inheritdoc/>
    public Task<AgendaItemDto> Handle(AddAgendaItemCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AgendaItemDto> HandleCoreAsync(AddAgendaItemCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireManageAsync(cancellationToken).ConfigureAwait(false);
        var meeting = await MeetingRules.RequireAsync(meetings, request.MeetingId, cancellationToken).ConfigureAwait(false);
        MeetingRules.EnsureEditable(meeting);
        var existing = await items.ListAsync(i => i.MeetingId == meeting.Id, cancellationToken).ConfigureAwait(false);
        var item = new AssociationMeetingAgendaItem
        {
            MeetingId = meeting.Id,
            Position = existing.Count == 0 ? 1 : existing.Max(i => i.Position) + 1,
            Title = request.Title!,
            Description = request.Description,
        };
        await items.AddAsync(item, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return MeetingMapping.ToDto(item);
    }
}
