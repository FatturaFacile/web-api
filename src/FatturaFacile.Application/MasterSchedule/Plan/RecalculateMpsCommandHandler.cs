// <copyright file="RecalculateMpsCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.MasterSchedule.Common;
using MediatR;

namespace FatturaFacile.Application.MasterSchedule.Plan;

/// <summary>Handles <see cref="RecalculateMpsCommand"/>.</summary>
/// <param name="store">The schedule reader.</param>
/// <param name="recalculator">The recalculation.</param>
public sealed class RecalculateMpsCommandHandler(MpsStore store, MpsRecalculator recalculator) : IRequestHandler<RecalculateMpsCommand, MpsRecalculationDto>
{
    /// <inheritdoc/>
    public Task<MpsRecalculationDto> Handle(RecalculateMpsCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<MpsRecalculationDto> HandleCoreAsync(RecalculateMpsCommand request, CancellationToken cancellationToken)
    {
        var horizon = await store.HorizonAsync(request.HorizonId, cancellationToken).ConfigureAwait(false);
        return await recalculator.RecalculateAsync(horizon, cancellationToken).ConfigureAwait(false);
    }
}
