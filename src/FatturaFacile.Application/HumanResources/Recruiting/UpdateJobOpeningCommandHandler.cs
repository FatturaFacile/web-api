// <copyright file="UpdateJobOpeningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using FluentValidation.Results;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="UpdateJobOpeningCommand"/>.</summary>
/// <param name="openings">The openings.</param>
/// <param name="positions">The positions.</param>
/// <param name="vacancy">The vacancy rules.</param>
/// <param name="loader">Builds the view.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class UpdateJobOpeningCommandHandler(
    IRepository<JobOpening> openings,
    IRepository<Position> positions,
    RecruitingVacancy vacancy,
    JobOpeningLoader loader,
    IUnitOfWork unitOfWork) : IRequestHandler<UpdateJobOpeningCommand, JobOpeningDto>
{
    /// <inheritdoc/>
    public Task<JobOpeningDto> Handle(UpdateJobOpeningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOpeningDto> HandleCoreAsync(UpdateJobOpeningCommand request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        var input = request.Input;
        var seatsChanged = false;
        if (input.PositionId.Or(fallback: null) is { } positionId && positionId != opening.PositionId)
        {
            var position = await positions.GetByIdAsync(positionId, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.PositionNotFound();
            opening.PositionId = position.Id;
            opening.DepartmentId = position.DepartmentId;
            seatsChanged = true;
        }

        if (input.LocationSite.HasValue)
        {
            opening.LocationSite = input.LocationSite.Value!;
        }

        if (input.EmploymentType.HasValue)
        {
            opening.EmploymentType = input.EmploymentType.Value!;
        }

        if (input.ClosesAt.HasValue)
        {
            opening.ClosesAt = input.ClosesAt.Value;
        }

        if (input.OpeningsCount.Or(fallback: null) is { } count)
        {
            if (count < opening.HiresCount)
            {
                throw new ValidationException([new ValidationFailure("openings_count", "The number of openings cannot be lower than the hires already made.")]);
            }

            seatsChanged |= count != opening.OpeningsCount;
            opening.OpeningsCount = count;
        }

        if (input.PublishedLanguages.Or(fallback: null) is { } languages)
        {
            opening.PublishedLanguages = JobOpeningTexts.WriteLanguages(languages);
        }

        if (input.Translations.Or(fallback: null) is { } sent)
        {
            var merged = new Dictionary<string, JobOpeningTranslation>(JobOpeningTexts.Translations(opening.Translations), StringComparer.Ordinal);
            foreach (var (locale, texts) in JobOpeningTexts.ParseSent(sent))
            {
                merged[locale] = texts;
            }

            opening.Translations = JobOpeningTexts.WriteTranslations(merged);
        }

        if (input.SalaryRangePublic.HasValue)
        {
            JobOpeningChanges.ApplySalary(opening, input.SalaryRangePublic.Value);
        }

        var failures = JobOpeningCompleteness.Failures(opening);
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        if (seatsChanged && JobOpeningStatuses.Open.Contains(opening.Status, StringComparer.Ordinal)
            && await vacancy.AvailableAsync(opening.PositionId, opening.Id, cancellationToken).ConfigureAwait(false) < JobOpeningTexts.Remaining(opening))
        {
            throw RecruitingOpeningErrors.NoVacancy();
        }

        openings.Update(opening);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0];
    }
}
