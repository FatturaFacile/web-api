// <copyright file="CloseJobOpeningCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="CloseJobOpeningCommand"/>.</summary>
/// <param name="openings">The openings.</param>
/// <param name="loader">Builds the view.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class CloseJobOpeningCommandHandler(IRepository<JobOpening> openings, JobOpeningLoader loader, TimeProvider clock, IUnitOfWork unitOfWork)
    : IRequestHandler<CloseJobOpeningCommand, JobOpeningDto>
{
    /// <inheritdoc/>
    public Task<JobOpeningDto> Handle(CloseJobOpeningCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOpeningDto> HandleCoreAsync(CloseJobOpeningCommand request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        if (JobOpeningStatuses.Closed.Contains(opening.Status, StringComparer.Ordinal))
        {
            throw RecruitingOpeningErrors.OpeningNotOpen();
        }

        opening.Status = string.Equals(request.Outcome.Value, "filled", StringComparison.Ordinal) ? JobOpeningStatuses.ClosedFilled : JobOpeningStatuses.Cancelled;
        opening.ClosedAt = clock.GetUtcNow().UtcDateTime;
        openings.Update(opening);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0];
    }
}
