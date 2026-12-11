// <copyright file="RecognizeRevenueCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Revenue;

/// <summary>
/// Handles <see cref="RecognizeRevenueCommand"/> (Laravel "RevenueRecognitionService::recognizeRevenue"). It is not transactional as a
/// whole: every month is posted and saved on its own, so a month the ledger refuses does not hold back the others.
/// </summary>
/// <param name="recognizer">The revenue recognition.</param>
/// <param name="calendar">The calendar of the active company.</param>
public sealed class RecognizeRevenueCommandHandler(RevenueRecognizer recognizer, ITenantCalendar calendar)
    : IRequestHandler<RecognizeRevenueCommand, RecognitionResultDto>
{
    /// <inheritdoc/>
    public Task<RecognitionResultDto> Handle(RecognizeRevenueCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<RecognitionResultDto> HandleCoreAsync(RecognizeRevenueCommand command, CancellationToken cancellationToken)
    {
        var asOf = command.PeriodDate.Value ?? await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return await recognizer.RecognizeAsync(asOf, cancellationToken).ConfigureAwait(false);
    }
}
