// <copyright file="AssignTrainingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="AssignTrainingCommand"/>: the cost and the currency come from the course unless the cost is overridden.</summary>
/// <param name="courses">The training courses.</param>
/// <param name="records">The training records.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class AssignTrainingCommandHandler(IRepository<TrainingCourse> courses, IRepository<TrainingRecord> records, IUnitOfWork unitOfWork, TimeProvider clock)
    : IRequestHandler<AssignTrainingCommand, TrainingRecordDto>
{
    /// <inheritdoc/>
    public Task<TrainingRecordDto> Handle(AssignTrainingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TrainingRecordDto> HandleCoreAsync(AssignTrainingCommand request, CancellationToken cancellationToken)
    {
        var course = await courses.GetByIdAsync(request.CourseId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw TalentErrors.TrainingCourseNotFound();
        var today = TalentDates.Today(clock);
        var record = new TrainingRecord
        {
            EmployeeId = request.EmployeeId.Value!.Value,
            CourseId = course.Id,
            EnrollmentNumber = TalentNumbers.Enrollment(today),
            Status = TrainingRecordStatuses.Assigned,
            AssignedDate = today,
            ScheduledDate = request.ScheduledDate.Or(fallback: null) ?? today.AddDays(TrainingRules.DefaultScheduleDays),
            CostAmount = request.OverrideCost.Or(fallback: null) ?? course.CostPerParticipant,
            Currency = course.Currency,
            Notes = request.Notes.Or(fallback: null),
        };
        await records.AddAsync(record, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TalentViews.RecordOf(record);
    }
}
