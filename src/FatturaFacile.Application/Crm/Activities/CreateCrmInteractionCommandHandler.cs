// <copyright file="CreateCrmInteractionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Crm.Common;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Crm.Activities;

/// <summary>Handles <see cref="CreateCrmInteractionCommand"/>.</summary>
/// <param name="activities">The activities.</param>
/// <param name="contacts">The contacts.</param>
/// <param name="references">The references.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateCrmInteractionCommandHandler(
    IRepository<CrmActivity> activities,
    IRepository<Contact> contacts,
    CrmReferences references,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<CreateCrmInteractionCommand, CrmActivityDto>
{
    /// <inheritdoc/>
    public Task<CrmActivityDto> Handle(CreateCrmInteractionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CrmActivityDto> HandleCoreAsync(CreateCrmInteractionCommand request, CancellationToken cancellationToken)
    {
        var contactId = request.ContactId;
        if (!await contacts.AnyAsync(c => c.Id == contactId, cancellationToken).ConfigureAwait(false))
        {
            throw EntityNotFoundException.For(nameof(Contact), contactId);
        }

        var activity = new CrmActivity
        {
            Subject = request.Subject!,
            Type = request.Type!,
            Status = CrmActivityStatuses.Completed,
            CompletedAt = request.OccurredAt ?? clock.UtcNow,
            AssignedUserId = references.ActorId,
            CreatedByUserId = references.ActorId,
            RelatedType = CrmRelatedTypes.Contact,
            RelatedId = contactId,
            DurationMinutes = request.DurationMinutes,
            Location = request.Location,
            Notes = request.Notes,
            Outcome = request.Outcome,
        };
        await activities.AddAsync(activity, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<CrmActivityDto>(activity);
    }
}
