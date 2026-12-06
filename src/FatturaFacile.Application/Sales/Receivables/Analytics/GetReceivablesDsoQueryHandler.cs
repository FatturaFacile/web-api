// <copyright file="GetReceivablesDsoQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetReceivablesDsoQuery"/>.
/// </summary>
/// <param name="reader">The DSO reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work (the open items are synchronized on the way).</param>
public sealed class GetReceivablesDsoQueryHandler(DsoReader reader, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GetReceivablesDsoQuery, DsoDto>
{
    /// <summary>The period of the calculation when the request does not set one.</summary>
    public const int DefaultPeriodDays = 90;

    /// <inheritdoc/>
    public Task<DsoDto> Handle(GetReceivablesDsoQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<DsoDto> HandleCoreAsync(GetReceivablesDsoQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var days = int.TryParse(request.PeriodDays, NumberStyles.Integer, CultureInfo.InvariantCulture, out var period) ? period : DefaultPeriodDays;
        var dso = await reader.CalculateAsync(today, request.CustomerId, days, ReceivablesQueryRules.NormalizeCurrency(request.Currency), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return dso;
    }
}
