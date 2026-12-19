// <copyright file="CreateJobOpeningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using FatturaFacile.Application.HumanResources.Common;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using FluentValidation;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="CreateJobOpeningCommand"/>.</summary>
/// <param name="openings">The openings.</param>
/// <param name="positions">The positions.</param>
/// <param name="vacancy">The vacancy rules.</param>
/// <param name="loader">Builds the view.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CreateJobOpeningCommandHandler(
    IRepository<JobOpening> openings,
    IRepository<Position> positions,
    RecruitingVacancy vacancy,
    JobOpeningLoader loader,
    TimeProvider clock,
    IUnitOfWork unitOfWork) : IRequestHandler<CreateJobOpeningCommand, JobOpeningDto>
{
    private const string ReferenceAlphabet = "ABCDEFGHIJKLMNOPQRSTUVWXYZ0123456789";

    /// <inheritdoc/>
    public Task<JobOpeningDto> Handle(CreateJobOpeningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOpeningDto> HandleCoreAsync(CreateJobOpeningCommand request, CancellationToken cancellationToken)
    {
        var input = request.Input;
        var position = await positions.GetByIdAsync(input.PositionId.Value!.Value, cancellationToken).ConfigureAwait(false) ?? throw HrErrors.PositionNotFound();
        var count = input.OpeningsCount.Or(fallback: null) ?? 1;
        if (await vacancy.AvailableAsync(position.Id, excludingOpening: null, cancellationToken).ConfigureAwait(false) < count)
        {
            throw RecruitingOpeningErrors.NoVacancy();
        }

        var opening = new JobOpening
        {
            Reference = await NextReferenceAsync(cancellationToken).ConfigureAwait(false),
            PositionId = position.Id,
            DepartmentId = position.DepartmentId,
            LocationSite = input.LocationSite.Value!,
            EmploymentType = input.EmploymentType.Value!,
            OpeningsCount = count,
            ClosesAt = input.ClosesAt.Or(fallback: null),
            PublishedLanguages = JobOpeningTexts.WriteLanguages(input.PublishedLanguages.Value!),
            Translations = JobOpeningTexts.WriteTranslations(JobOpeningTexts.ParseSent(input.Translations.Value ?? default)),
        };
        JobOpeningChanges.ApplySalary(opening, input.SalaryRangePublic.Or(fallback: null));
        var failures = JobOpeningCompleteness.Failures(opening);
        if (failures.Count > 0)
        {
            throw new ValidationException(failures);
        }

        await openings.AddAsync(opening, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0];
    }

    private async Task<string> NextReferenceAsync(CancellationToken cancellationToken)
    {
        while (true)
        {
            var reference = $"JOB-{clock.GetUtcNow().Year.ToString(CultureInfo.InvariantCulture)}-{RandomNumberGenerator.GetString(ReferenceAlphabet, 6)}";
            if (!await openings.AnyAsync(x => x.Reference == reference, cancellationToken).ConfigureAwait(false))
            {
                return reference;
            }
        }
    }
}
