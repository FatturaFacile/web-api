// <copyright file="GetFxRevaluationQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.Currencies.Revaluations;

/// <summary>Handles <see cref="GetFxRevaluationQuery"/>.</summary>
/// <param name="store">The revaluation store.</param>
public sealed class GetFxRevaluationQueryHandler(CurrencyFxRevaluationStore store) : IRequestHandler<GetFxRevaluationQuery, CurrencyFxRevaluationDto>
{
    /// <inheritdoc/>
    public Task<CurrencyFxRevaluationDto> Handle(GetFxRevaluationQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CurrencyFxRevaluationDto> HandleCoreAsync(GetFxRevaluationQuery request, CancellationToken cancellationToken) =>
        await store.PresentAsync(await store.GetAsync(request.Id, cancellationToken).ConfigureAwait(false), cancellationToken).ConfigureAwait(false);
}
