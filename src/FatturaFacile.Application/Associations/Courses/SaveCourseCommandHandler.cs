// <copyright file="SaveCourseCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Catalogs;
using FatturaFacile.Application.Associations.Common;
using FatturaFacile.Application.Common.Exceptions;
using FatturaFacile.Domain.Associations;
using FatturaFacile.Domain.Repositories;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Handles <see cref="SaveCourseCommand"/>.</summary>
/// <param name="courses">The course repository.</param>
/// <param name="references">The reference checker.</param>
/// <param name="years">The year repository.</param>
/// <param name="resources">The resource repository.</param>
/// <param name="areas">The access area repository.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class SaveCourseCommandHandler(
    IRepository<AssociationCourse> courses,
    CatalogReferences references,
    IRepository<AssociationYear> years,
    IRepository<AssociationResource> resources,
    IRepository<AssociationAccessArea> areas,
    IUnitOfWork unitOfWork)
    : IRequestHandler<SaveCourseCommand, CourseDto>
{
    /// <inheritdoc/>
    public Task<CourseDto> Handle(SaveCourseCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static ValidationException Invalid(string field, string message) =>
        new([new ValidationFailure(field, message)]);

    private static ValidationException Unknown(string field) => Invalid(field, "The selected value does not exist.");

    private static void Apply(AssociationCourse course, CourseFields fields)
    {
        course.Title = fields.Title!;
        course.StartsOn = fields.StartsOn!.Value;

        if (fields.Has(nameof(CourseFields.Kind)))
        {
            course.Kind = fields.Kind!;
        }

        if (fields.Has(nameof(CourseFields.Code)))
        {
            course.Code = fields.Code;
        }

        if (fields.Has(nameof(CourseFields.Description)))
        {
            course.Description = fields.Description;
        }

        if (fields.Has(nameof(CourseFields.Location)))
        {
            course.Location = fields.Location;
        }

        if (fields.Has(nameof(CourseFields.YearId)))
        {
            course.YearId = fields.YearId;
        }

        if (fields.Has(nameof(CourseFields.DisciplineId)))
        {
            course.DisciplineId = fields.DisciplineId;
        }

        if (fields.Has(nameof(CourseFields.DepartmentId)))
        {
            course.DepartmentId = fields.DepartmentId;
        }

        if (fields.Has(nameof(CourseFields.ResourceId)))
        {
            course.ResourceId = fields.ResourceId;
        }

        if (fields.Has(nameof(CourseFields.AccessAreaId)))
        {
            course.AccessAreaId = fields.AccessAreaId;
        }

        if (fields.Has(nameof(CourseFields.CostCenterId)))
        {
            course.CostCenterId = fields.CostCenterId;
        }

        if (fields.Has(nameof(CourseFields.FeePlanId)))
        {
            course.FeePlanId = fields.FeePlanId;
        }

        if (fields.Has(nameof(CourseFields.EndsOn)))
        {
            course.EndsOn = fields.EndsOn;
        }

        if (fields.Has(nameof(CourseFields.Capacity)))
        {
            course.Capacity = fields.Capacity;
        }

        if (fields.Has(nameof(CourseFields.WaitlistEnabled)))
        {
            course.WaitlistEnabled = fields.WaitlistEnabled!.Value;
        }

        if (fields.Has(nameof(CourseFields.AutoCloseWhenFull)))
        {
            course.AutoCloseWhenFull = fields.AutoCloseWhenFull!.Value;
        }

        if (fields.Has(nameof(CourseFields.RegistrationsOpen)))
        {
            course.RegistrationsOpen = fields.RegistrationsOpen!.Value;
        }

        if (fields.Has(nameof(CourseFields.RequiredCertificate)))
        {
            course.RequiredCertificate = fields.RequiredCertificate;
        }

        if (fields.Has(nameof(CourseFields.Status)))
        {
            course.Status = fields.Status!;
        }
    }

    private async Task CheckReferencesAsync(CourseFields fields, CancellationToken cancellationToken)
    {
        if (fields.YearId is { } yearId && !await years.AnyAsync(y => y.Id == yearId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("year_id");
        }

        if (fields.ResourceId is { } resourceId && !await resources.AnyAsync(r => r.Id == resourceId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("resource_id");
        }

        if (fields.AccessAreaId is { } areaId && !await areas.AnyAsync(a => a.Id == areaId, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown("access_area_id");
        }

        await RequireAsync(CatalogReference.Discipline, fields.DisciplineId, "discipline_id", cancellationToken).ConfigureAwait(false);
        await RequireAsync(CatalogReference.Department, fields.DepartmentId, "department_id", cancellationToken).ConfigureAwait(false);
        await RequireAsync(CatalogReference.FeePlan, fields.FeePlanId, "fee_plan_id", cancellationToken).ConfigureAwait(false);
        await RequireAsync(CatalogReference.CostCenter, fields.CostCenterId, "cost_center_id", cancellationToken).ConfigureAwait(false);
    }

    private async Task RequireAsync(CatalogReference reference, Guid? id, string field, CancellationToken cancellationToken)
    {
        if (id is { } value && !await references.ExistsAsync(reference, value, cancellationToken).ConfigureAwait(false))
        {
            throw Unknown(field);
        }
    }

    private async Task<CourseDto> HandleCoreAsync(SaveCourseCommand request, CancellationToken cancellationToken)
    {
        var fields = request.Fields;
        var course = request.Id is { } id
            ? await courses.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw AssociationErrors.NotFound("Course not found.")
            : null;
        await CheckReferencesAsync(fields, cancellationToken).ConfigureAwait(false);

        var isNew = course is null;
        course ??= new AssociationCourse();
        Apply(course, fields);
        if (course.EndsOn < course.StartsOn)
        {
            throw Invalid("ends_on", "The end must not be before the start.");
        }

        if (isNew)
        {
            await courses.AddAsync(course, cancellationToken).ConfigureAwait(false);
        }

        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return CourseListing.ToDto(course);
    }
}
