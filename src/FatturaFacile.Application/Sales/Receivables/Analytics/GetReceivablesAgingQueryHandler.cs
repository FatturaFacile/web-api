// <copyright file="GetReceivablesAgingQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetReceivablesAgingQuery"/>.
/// </summary>
/// <param name="reader">The aging reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work (the open items are synchronized on the way).</param>
public sealed class GetReceivablesAgingQueryHandler(ReceivableAgingReader reader, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GetReceivablesAgingQuery, ReceivablesAgingDto>
{
    /// <inheritdoc/>
    public Task<ReceivablesAgingDto> Handle(GetReceivablesAgingQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ReceivablesAgingDto> HandleCoreAsync(GetReceivablesAgingQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var aging = await reader.AgingAsync(today, request.CustomerId, ReceivablesQueryRules.NormalizeCurrency(request.Currency), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return aging;
    }
}
