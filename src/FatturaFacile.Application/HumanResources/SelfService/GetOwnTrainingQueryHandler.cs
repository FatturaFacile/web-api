// <copyright file="GetOwnTrainingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.SelfService;

/// <summary>Handles <see cref="GetOwnTrainingQuery"/>.</summary>
/// <param name="own">The own employee.</param>
/// <param name="records">The training records.</param>
/// <param name="courses">The courses.</param>
/// <param name="certifications">The certifications.</param>
public sealed class GetOwnTrainingQueryHandler(OwnEmployee own, IRepository<TrainingRecord> records, IRepository<TrainingCourse> courses, IRepository<Certification> certifications)
    : IRequestHandler<GetOwnTrainingQuery, OwnTrainingDto>
{
    /// <inheritdoc/>
    public Task<OwnTrainingDto> Handle(GetOwnTrainingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<OwnTrainingDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var id = (await own.GetAsync(cancellationToken).ConfigureAwait(false)).Id;
        var enrolled = await records.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        Guid[] courseIds = [.. enrolled.Select(x => x.CourseId).Distinct()];
        var byCourse = (await courses.ListAsync(x => courseIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var held = await certifications.ListAsync(x => x.EmployeeId == id, cancellationToken).ConfigureAwait(false);
        return new OwnTrainingDto(
            [
                .. enrolled.OrderByDescending(x => x.AssignedDate).Select(x =>
                {
                    _ = byCourse.TryGetValue(x.CourseId, out var course);
                    return new OwnTrainingRecordDto(x.Id, course?.CourseCode, course?.Title, course?.Category, x.Status, x.AssignedDate, x.ScheduledDate, x.CompletedDate);
                }),
            ],
            [.. held.OrderBy(x => x.ExpiryDate is null).ThenBy(x => x.ExpiryDate).Select(x => new OwnCertificationDto(x.Id, x.Code, x.Name, x.IssueDate, x.ExpiryDate, x.Status))]);
    }
}
