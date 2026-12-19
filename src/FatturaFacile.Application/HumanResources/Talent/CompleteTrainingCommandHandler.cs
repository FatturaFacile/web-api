// <copyright file="CompleteTrainingCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="CompleteTrainingCommand"/>: the certificate stays valid for the validity of the course.</summary>
/// <param name="records">The training records.</param>
/// <param name="courses">The training courses.</param>
/// <param name="certifications">The certifications.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class CompleteTrainingCommandHandler(
    IRepository<TrainingRecord> records,
    IRepository<TrainingCourse> courses,
    IRepository<Certification> certifications,
    IUnitOfWork unitOfWork,
    TimeProvider clock) : IRequestHandler<CompleteTrainingCommand, TrainingRecordDto>
{
    /// <inheritdoc/>
    public Task<TrainingRecordDto> Handle(CompleteTrainingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TrainingRecordDto> HandleCoreAsync(CompleteTrainingCommand request, CancellationToken cancellationToken)
    {
        var record = await records.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw TalentErrors.TrainingRecordNotFound();
        if (string.Equals(record.Status, TrainingRecordStatuses.Completed, StringComparison.Ordinal))
        {
            throw TalentErrors.TrainingCompleted();
        }

        var course = await courses.GetByIdAsync(record.CourseId, cancellationToken).ConfigureAwait(false) ?? throw TalentErrors.TrainingCourseNotFound();
        var today = TalentDates.Today(clock);
        record.Status = TrainingRecordStatuses.Completed;
        record.CompletedDate = today;
        record.Score = request.Score.Or(fallback: null) ?? TrainingRules.DefaultScore;
        record.IsLocked = false;
        record.CertificateIssued = true;
        var months = course.ValidityMonths is > 0 ? course.ValidityMonths.Value : TrainingRules.DefaultValidityMonths;
        await certifications.AddAsync(
            new Certification
            {
                EmployeeId = record.EmployeeId,
                CourseId = course.Id,
                Code = "CERT-" + course.CourseCode,
                Name = course.Title + " Certificate",
                CertificateNumber = TalentNumbers.Certificate(today),
                IssuingAuthority = TrainingRules.IssuingAuthority,
                IssueDate = today,
                ExpiryDate = today.AddMonths(months),
                Status = CertificationStatuses.Active,
                IsMandatory = true,
            },
            cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TalentViews.RecordOf(record);
    }
}
