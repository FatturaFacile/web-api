// <copyright file="GetJobOpeningQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Handles <see cref="GetJobOpeningQuery"/>.</summary>
/// <param name="openings">The openings.</param>
/// <param name="loader">Builds the view.</param>
public sealed class GetJobOpeningQueryHandler(IRepository<JobOpening> openings, JobOpeningLoader loader) : IRequestHandler<GetJobOpeningQuery, JobOpeningDto>
{
    /// <inheritdoc/>
    public Task<JobOpeningDto> Handle(GetJobOpeningQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<JobOpeningDto> HandleCoreAsync(GetJobOpeningQuery request, CancellationToken cancellationToken)
    {
        var opening = await openings.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false) ?? throw RecruitingOpeningErrors.OpeningNotFound();
        return (await loader.ViewAsync([opening], cancellationToken).ConfigureAwait(false))[0];
    }
}
