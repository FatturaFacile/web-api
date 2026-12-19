// <copyright file="CandidateFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.HumanResources.Recruiting;

/// <summary>Finds candidate applications for the handlers and refuses the ones whose data were erased.</summary>
/// <param name="applications">The candidate applications.</param>
public sealed class CandidateFinder(IRepository<CandidateApplication> applications)
{
    /// <summary>Finds an application.</summary>
    /// <param name="id">The identifier of the application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The application found.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">There is no such application.</exception>
    public async Task<CandidateApplication> FindAsync(Guid id, CancellationToken cancellationToken) =>
        await applications.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CandidateErrors.NotFound();

    /// <summary>Finds an application whose data were not erased.</summary>
    /// <param name="id">The identifier of the application.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The application that can be changed.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">There is no such application.</exception>
    /// <exception cref="FatturaFacile.Domain.Exceptions.ConflictException">The data of the candidate were erased.</exception>
    public async Task<CandidateApplication> FindEditableAsync(Guid id, CancellationToken cancellationToken)
    {
        var application = await FindAsync(id, cancellationToken).ConfigureAwait(false);
        return application.AnonymizedAt is null ? application : throw RecruitingOpeningErrors.CandidateAnonymized();
    }
}
