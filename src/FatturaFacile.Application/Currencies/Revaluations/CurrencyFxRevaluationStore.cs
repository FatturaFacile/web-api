// <copyright file="CurrencyFxRevaluationStore.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Treasury;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Reads the revaluations of the company with their lines.</summary>
/// <param name="revaluations">The revaluations.</param>
/// <param name="lines">The lines.</param>
public sealed class CurrencyFxRevaluationStore(IRepository<CurrencyFxRevaluation> revaluations, IRepository<CurrencyFxRevaluationLine> lines)
{
    /// <summary>Gets a revaluation.</summary>
    /// <param name="id">The revaluation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored row.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The revaluation does not exist.</exception>
    public async Task<CurrencyFxRevaluation> GetAsync(Guid id, CancellationToken cancellationToken) =>
        await revaluations.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw FxRevaluationErrors.NotFound();

    /// <summary>Gets the lines of a revaluation.</summary>
    /// <param name="id">The revaluation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<CurrencyFxRevaluationLine>> LinesAsync(Guid id, CancellationToken cancellationToken) =>
        lines.ListAsync(l => l.RevaluationId == id, cancellationToken);

    /// <summary>Presents a revaluation with its lines.</summary>
    /// <param name="revaluation">The revaluation.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<CurrencyFxRevaluationDto> PresentAsync(CurrencyFxRevaluation revaluation, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(revaluation);
        return PresentCoreAsync(revaluation, cancellationToken);
    }

    private async Task<CurrencyFxRevaluationDto> PresentCoreAsync(CurrencyFxRevaluation revaluation, CancellationToken cancellationToken) =>
        CurrencyFxRevaluationDto.From(revaluation, await LinesAsync(revaluation.Id, cancellationToken).ConfigureAwait(false));
}
