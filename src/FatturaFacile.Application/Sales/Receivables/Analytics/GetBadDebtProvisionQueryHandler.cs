// <copyright file="GetBadDebtProvisionQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Sales.Receivables.Analytics;

/// <summary>
/// Handles <see cref="GetBadDebtProvisionQuery"/>.
/// </summary>
/// <param name="reader">The provision reader.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="unitOfWork">The unit of work (the open items are synchronized on the way).</param>
public sealed class GetBadDebtProvisionQueryHandler(BadDebtProvisionReader reader, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<GetBadDebtProvisionQuery, ProvisionDto>
{
    /// <inheritdoc/>
    public Task<ProvisionDto> Handle(GetBadDebtProvisionQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<ProvisionDto> HandleCoreAsync(GetBadDebtProvisionQuery request, CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var provision = await reader.CalculateAsync(today, request.CustomerId, ReceivablesQueryRules.NormalizeCurrency(request.Currency), cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return provision;
    }
}
