// <copyright file="CalculateGanacheCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ArtisanalGelato.Services;
using MediatR;

namespace FatturaFacile.Application.ArtisanalGelato.Ganache;

/// <summary>
/// Handles <see cref="CalculateGanacheCommand"/>.
/// </summary>
/// <param name="graphLoader">The recipe graph loader.</param>
public sealed class CalculateGanacheCommandHandler(GelatoRecipeGraphLoader graphLoader)
    : IRequestHandler<CalculateGanacheCommand, GanacheCalculationDto>
{
    /// <inheritdoc/>
    public Task<GanacheCalculationDto> Handle(CalculateGanacheCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<GanacheCalculationDto> HandleCoreAsync(CalculateGanacheCommand request, CancellationToken cancellationToken)
    {
        var lines = request.Lines.Value ?? [];
        var engineLines = await graphLoader.LoadEngineLinesAsync(lines, selfId: null, cancellationToken).ConfigureAwait(false);
        return GanacheWaterActivityCalculator.Calculate(engineLines);
    }
}
