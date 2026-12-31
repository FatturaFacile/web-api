// <copyright file="GetTaxSwissScheduleQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Handles <see cref="GetTaxSwissScheduleQuery"/>.</summary>
/// <param name="store">The plans.</param>
public sealed class GetTaxSwissScheduleQueryHandler(TaxSwissSchedules store) : IRequestHandler<GetTaxSwissScheduleQuery, TaxSwissScheduleDetailDto>
{
    /// <inheritdoc/>
    public Task<TaxSwissScheduleDetailDto> Handle(GetTaxSwissScheduleQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<TaxSwissScheduleDetailDto> HandleCoreAsync(GetTaxSwissScheduleQuery request, CancellationToken cancellationToken)
    {
        var schedule = await store.RequireAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var rows = await store.InstallmentsAsync(schedule.Id, cancellationToken).ConfigureAwait(false);
        return new TaxSwissScheduleDetailDto(store.Present(schedule, rows), TaxSwissSchedules.Issues(rows));
    }
}
