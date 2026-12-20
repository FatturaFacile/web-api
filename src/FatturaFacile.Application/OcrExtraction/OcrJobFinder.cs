// <copyright file="OcrJobFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.OcrExtraction;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OcrExtraction;

/// <summary>Finds the extraction jobs of the company.</summary>
/// <param name="jobs">The jobs.</param>
public sealed class OcrJobFinder(IRepository<OcrExtractionJob> jobs)
{
    /// <summary>Finds a job of the company.</summary>
    /// <param name="id">The job.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The job found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The job does not exist in the company.</exception>
    public async Task<OcrExtractionJob> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await jobs.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw OcrErrors.JobNotFound();
}
