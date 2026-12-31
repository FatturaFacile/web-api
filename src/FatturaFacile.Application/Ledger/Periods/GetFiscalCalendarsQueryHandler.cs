// <copyright file="GetFiscalCalendarsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Ledger.Periods;

/// <summary>
/// Handles <see cref="GetFiscalCalendarsQuery"/>.
/// </summary>
/// <param name="calendars">The fiscal calendar repository.</param>
public sealed class GetFiscalCalendarsQueryHandler(IRepository<FiscalCalendar> calendars)
    : IRequestHandler<GetFiscalCalendarsQuery, IReadOnlyList<FiscalCalendarDto>>
{
    /// <inheritdoc/>
    public async Task<IReadOnlyList<FiscalCalendarDto>> Handle(GetFiscalCalendarsQuery request, CancellationToken cancellationToken)
    {
        var found = await calendars.ListAsync(predicate: null, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(c => c.Code, StringComparer.Ordinal).Select(FiscalCalendarDto.From)];
    }
}
