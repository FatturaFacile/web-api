// <copyright file="GetDailyCheckQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using MediatR;

namespace FatturaFacile.Application.AdventureParks.DailyChecks;

/// <summary>
/// Handles <see cref="GetDailyCheckQuery"/>.
/// </summary>
/// <param name="reader">The checks.</param>
/// <param name="clock">The clock.</param>
public sealed class GetDailyCheckQueryHandler(DailyCheckReader reader, IDateTimeProvider clock) : IRequestHandler<GetDailyCheckQuery, DailyCheckDto?>
{
    /// <inheritdoc/>
    public Task<DailyCheckDto?> Handle(GetDailyCheckQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request.Date, cancellationToken);
    }

    private async Task<DailyCheckDto?> HandleCoreAsync(string? date, CancellationToken cancellationToken)
    {
        var day = string.IsNullOrEmpty(date)
            ? DateOnly.FromDateTime(clock.UtcNow)
            : DateOnly.ParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture);
        var check = await reader.ForDayAsync(day, cancellationToken).ConfigureAwait(false);
        return check is null ? null : DailyCheckDto.From(check);
    }
}
