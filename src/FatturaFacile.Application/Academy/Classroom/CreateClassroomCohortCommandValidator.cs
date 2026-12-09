// <copyright file="CreateClassroomCohortCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Academy;
using FatturaFacile.Domain.Repositories;
using FluentValidation;

namespace FatturaFacile.Application.Academy.Classroom;

/// <summary>
/// Validates <see cref="CreateClassroomCohortCommand"/> (Laravel "CreateClassroomCohortRequest").
/// </summary>
public sealed class CreateClassroomCohortCommandValidator : AbstractValidator<CreateClassroomCohortCommand>
{
    /// <summary>The maximum number of assigned tracks.</summary>
    public const int MaximumTracks = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="CreateClassroomCohortCommandValidator"/> class.
    /// </summary>
    /// <param name="tracks">The tracks visible to the tenant.</param>
    /// <param name="clock">The clock.</param>
    public CreateClassroomCohortCommandValidator(IRepository<AcademyLearningTrack> tracks, IDateTimeProvider clock)
    {
        _ = RuleFor(c => c.Name)
            .Must(name => !string.IsNullOrWhiteSpace(name))
            .WithMessage("The name field is required.")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.Name)
            .Must(name => name is null || name.Length <= ClassroomCohort.NameMaxLength)
            .WithMessage("The name field must not be greater than 160 characters.")
            .OverridePropertyName("name");
        _ = RuleFor(c => c.TrackIds)
            .Must(ids => ids is null || ids.Count <= MaximumTracks)
            .WithMessage("The track ids field must not have more than 20 items.")
            .OverridePropertyName("track_ids");
        _ = RuleFor(c => c.TrackIds)
            .CustomAsync(async (ids, context, cancellationToken) =>
            {
                if (ids is null || ids.Count > MaximumTracks)
                {
                    return;
                }

                for (var index = 0; index < ids.Count; index++)
                {
                    var key = "track_ids." + index.ToString(CultureInfo.InvariantCulture);
                    if (!Guid.TryParse(ids[index], out var id))
                    {
                        context.AddFailure(key, $"The {key} field must be a valid UUID.");
                    }
                    else if (!await tracks.AnyAsync(t => t.Id == id, cancellationToken).ConfigureAwait(false))
                    {
                        context.AddFailure(key, $"The selected {key} is invalid.");
                    }
                }
            });
        _ = RuleFor(c => c.DueDate)
            .Must(date => date is null || date >= DateOnly.FromDateTime(clock.UtcNow))
            .WithMessage("The due date field must be a date after or equal to today.")
            .OverridePropertyName("due_date");
    }
}
