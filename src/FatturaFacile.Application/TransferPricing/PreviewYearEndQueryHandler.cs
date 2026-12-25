// <copyright file="PreviewYearEndQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TransferPricing;

/// <summary>Handles <see cref="PreviewYearEndQuery"/>.</summary>
/// <param name="agreements">The agreements.</param>
/// <param name="corridors">The monitor.</param>
public sealed class PreviewYearEndQueryHandler(AgreementViews agreements, CorridorService corridors)
    : IRequestHandler<PreviewYearEndQuery, CorridorIndicatorDto>
{
    /// <inheritdoc/>
    public Task<CorridorIndicatorDto> Handle(PreviewYearEndQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CorridorIndicatorDto> HandleCoreAsync(PreviewYearEndQuery request, CancellationToken cancellationToken)
    {
        var agreement = await agreements.RequireAsync(request.AgreementId, cancellationToken).ConfigureAwait(false);
        return await corridors.AdjustmentAsync(agreement, request.Input.FiscalYear!.Value, request.Input.Indicator, cancellationToken).ConfigureAwait(false);
    }
}
