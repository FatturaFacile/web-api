// <copyright file="EnrolChildcareActivityCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Childcare;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Childcare;

/// <summary>Enrols a child in an activity.</summary>
/// <param name="gate">The access gate.</param>
/// <param name="days">The day reader.</param>
/// <param name="activities">The activities.</param>
/// <param name="enrolments">The enrolments.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EnrolChildcareActivityCommandHandler(
    ChildcareAccessGate gate,
    ChildcareDayReader days,
    IRepository<ChildcareActivity> activities,
    IRepository<ChildcareActivityEnrolment> enrolments,
    IUnitOfWork unitOfWork,
    IMapper mapper)
    : IRequestHandler<EnrolChildcareActivityCommand, ChildcareActivityEnrolmentDto>
{
    /// <inheritdoc/>
    public Task<ChildcareActivityEnrolmentDto> Handle(EnrolChildcareActivityCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ChildcareActivityEnrolmentDto> HandleCoreAsync(EnrolChildcareActivityCommand request, CancellationToken cancellationToken)
    {
        await gate.RequireRecordsAsync(cancellationToken).ConfigureAwait(false);
        var activity = await activities.GetByIdAsync(request.ActivityId, cancellationToken).ConfigureAwait(false)
            ?? throw ChildcareErrors.NotFound();
        var child = await days.RequireReferencedChildAsync(request.ChildId!.Value, cancellationToken).ConfigureAwait(false);
        var from = request.ValidFrom!.Value;
        if (activity.Capacity > 0)
        {
            var taken = await enrolments
                .CountAsync(e => e.ActivityId == activity.Id && (e.ValidTo == null || e.ValidTo >= from), cancellationToken)
                .ConfigureAwait(false);
            if (taken >= activity.Capacity)
            {
                throw ChildcareErrors.RuleViolation("childcare.activity_full", "The activity is full.");
            }

            // Raises the version of the activity, so two concurrent enrolments cannot both take the last place.
            activities.Update(activity);
        }

        var enrolment = new ChildcareActivityEnrolment { ActivityId = activity.Id, ChildId = child.Id, ValidFrom = from, ValidTo = request.ValidTo };
        await enrolments.AddAsync(enrolment, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<ChildcareActivityEnrolmentDto>(enrolment);
    }
}
