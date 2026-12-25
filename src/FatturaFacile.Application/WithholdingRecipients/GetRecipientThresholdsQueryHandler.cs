// <copyright file="GetRecipientThresholdsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.WithholdingRecipients;

/// <summary>Handles <see cref="GetRecipientThresholdsQuery"/>.</summary>
/// <param name="records">The recipients.</param>
/// <param name="clock">The clock.</param>
public sealed class GetRecipientThresholdsQueryHandler(RecipientRecords records, IDateTimeProvider clock)
    : IRequestHandler<GetRecipientThresholdsQuery, RecipientThresholdsDto>
{
    /// <inheritdoc/>
    public Task<RecipientThresholdsDto> Handle(GetRecipientThresholdsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecipientThresholdsDto> HandleCoreAsync(GetRecipientThresholdsQuery request, CancellationToken cancellationToken)
    {
        var profile = await records.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var year = request.Year ?? clock.UtcNow.Year;
        var posted = await records.PostedAsync(profile.Id, year, cancellationToken).ConfigureAwait(false);
        return new RecipientThresholdsDto(year, RecipientThresholds.Of(profile, year, posted.Sum(s => s.GrossAmount)));
    }
}
