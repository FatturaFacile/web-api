// <copyright file="PreviewRenewalQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.BillsPortfolio.Common;
using FatturaFacile.Domain.BillsPortfolio;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>Handles <see cref="PreviewRenewalQuery"/>.</summary>
/// <param name="effects">The effects.</param>
/// <param name="calculator">The renewal figures.</param>
public sealed class PreviewRenewalQueryHandler(IRepository<PortfolioEffect> effects, RenewalCalculator calculator)
    : IRequestHandler<PreviewRenewalQuery, RenewalFiguresDto>
{
    /// <inheritdoc/>
    public Task<RenewalFiguresDto> Handle(PreviewRenewalQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RenewalFiguresDto> HandleCoreAsync(PreviewRenewalQuery request, CancellationToken cancellationToken)
    {
        var effect = await effects.GetByIdAsync(request.Terms.Id, cancellationToken).ConfigureAwait(false) ?? throw BillsPortfolioErrors.EffectNotFound();
        return await calculator.ComputeAsync(effect, request.Terms, cancellationToken).ConfigureAwait(false);
    }
}
