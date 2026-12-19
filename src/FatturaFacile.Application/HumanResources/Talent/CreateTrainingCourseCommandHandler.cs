// <copyright file="CreateTrainingCourseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Talent;

/// <summary>Handles <see cref="CreateTrainingCourseCommand"/>.</summary>
/// <param name="courses">The training courses.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateTrainingCourseCommandHandler(IRepository<TrainingCourse> courses, IUnitOfWork unitOfWork) : IRequestHandler<CreateTrainingCourseCommand, TrainingCourseDto>
{
    /// <summary>The default duration of a course, in hours.</summary>
    public const decimal DefaultHours = 8m;

    /// <inheritdoc/>
    public Task<TrainingCourseDto> Handle(CreateTrainingCourseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TrainingCourseDto> HandleCoreAsync(CreateTrainingCourseCommand request, CancellationToken cancellationToken)
    {
        var code = request.CourseCode.Value!.Trim();
        if (await courses.AnyAsync(x => x.CourseCode == code, cancellationToken).ConfigureAwait(false))
        {
            throw TalentErrors.CourseCodeExists();
        }

        var course = new TrainingCourse
        {
            CourseCode = code,
            Title = request.Title.Value!.Trim(),
            DurationHours = request.DurationHours.Or(fallback: null) ?? DefaultHours,
            CostPerParticipant = request.CostPerParticipant.Or(fallback: null) ?? 0m,
            ValidityMonths = request.ValidityMonths.Or(fallback: null) ?? TrainingRules.DefaultValidityMonths,
            IsMandatoryCompliance = request.IsMandatoryCompliance.Or(fallback: null) ?? false,
            IsActive = true,
        };
        if (request.Category.Or(fallback: null) is { } category)
        {
            course.Category = category.Trim();
        }

        if (request.Provider.Or(fallback: null) is { } provider)
        {
            course.Provider = provider.Trim();
        }

        await courses.AddAsync(course, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return TalentViews.CourseOf(course);
    }
}
