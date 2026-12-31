// <copyright file="ComputeStatutoryIndicatorsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Handles <see cref="ComputeStatutoryIndicatorsCommand"/>.</summary>
/// <param name="access">The lookups of dossiers.</param>
/// <param name="indicators">The indicators.</param>
/// <param name="deposits">The deposit packages.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ComputeStatutoryIndicatorsCommandHandler(
    DossierAccess access,
    IndicatorService indicators,
    DepositPackages deposits,
    IUnitOfWork unitOfWork)
    : IRequestHandler<ComputeStatutoryIndicatorsCommand, IndicatorsDto>
{
    /// <inheritdoc/>
    public Task<IndicatorsDto> Handle(ComputeStatutoryIndicatorsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IndicatorsDto> HandleCoreAsync(ComputeStatutoryIndicatorsCommand request, CancellationToken cancellationToken)
    {
        var dossier = await access.EditableAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var result = await indicators.ComputeAsync(dossier, request.WhatIf, cancellationToken).ConfigureAwait(false);
        var package = await deposits.EnsureAsync(dossier.Id, cancellationToken).ConfigureAwait(false);
        package.RatiosJson = StatutoryJson.Write(result);
        package.RatiosGeneratedAt = dossier.GeneratedAt;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }
}
