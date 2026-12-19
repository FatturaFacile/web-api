// <copyright file="PublishJobOpeningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="PublishJobOpeningCommand"/>: every published language needs its texts and the position needs vacant headcount.</summary>
/// <param name="openings">The openings.</param>
/// <param name="vacancy">The vacancy rules.</param>
/// <param name="loader">Builds the view.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PublishJobOpeningCommandHandler(IRepository<JobOpening> openings, RecruitingVacancy vacancy, JobOpeningLoader loader, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<PublishJobOpeningCommand, JobOpeningDto>
{
    /// <inheritdoc/>
    public Task<JobOpeningDto> Handle(PublishJobOpeningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOpeningDto> HandleCoreAsync(PublishJobOpeningCommand request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        if (JobOpeningStatuses.Closed.Contains(opening.Status, StringComparer.Ordinal))
        {
            throw RecruitingOpeningErrors.OpeningNotPublishable("A closed job opening cannot be published again.");
        }

        if (JobOpeningCompleteness.Failures(opening).Count > 0)
        {
            throw RecruitingOpeningErrors.OpeningNotPublishable("Every published language needs a title and a description.");
        }

        if (await vacancy.AvailableAsync(opening.PositionId, opening.Id, cancellationToken).ConfigureAwait(false) < JobOpeningTexts.Remaining(opening))
        {
            throw RecruitingOpeningErrors.OpeningNotPublishable("The position has no vacant headcount for this opening.");
        }

        opening.Status = request.InternalOnly.Or(fallback: null) == true ? JobOpeningStatuses.InternalOnly : JobOpeningStatuses.Published;
        opening.PublishedAt ??= clock.GetUtcNow().UtcDateTime;
        openings.Update(opening);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0];
    }
}
