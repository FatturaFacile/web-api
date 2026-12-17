// <copyright file="GetQualityKpisQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Quality.Nonconformities;
using MediatR;

namespace FatturaFacile.Application.Quality.Kpis;

/// <summary>Handles <see cref="GetQualityKpisQuery"/>.</summary>
/// <param name="reader">The indicator reader.</param>
/// <param name="records">The calendar.</param>
public sealed class GetQualityKpisQueryHandler(QualityKpiReader reader, NonconformityBook records) : IRequestHandler<GetQualityKpisQuery, QualityKpisDto>
{
    /// <inheritdoc/>
    public Task<QualityKpisDto> Handle(GetQualityKpisQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<QualityKpisDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var today = await records.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await reader.ReadAsync(today, cancellationToken).ConfigureAwait(false);
    }
}
