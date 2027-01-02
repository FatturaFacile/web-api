// <copyright file="SelfBillingSchedulerHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.SupplierPortals;
using MediatR;
using Microsoft.Extensions.Logging;

namespace FatturaFacile.Application.SupplierPortals.SelfBilling;

/// <summary>
/// The daily pass of a company: ended agreements expire, then every due agreement is billed. A broken business rule of one
/// agreement never stops the others. Runs are generated, never issued, on their own.
/// </summary>
/// <param name="store">The records.</param>
/// <param name="agreements">Expires the ended agreements.</param>
/// <param name="runs">Generates the runs.</param>
/// <param name="calendar">The calendar of the company.</param>
/// <param name="context">The unit of work.</param>
/// <param name="logger">The log.</param>
public sealed partial class SelfBillingSchedulerHandler(
    SelfBillingStore store,
    SelfBillingAgreements agreements,
    SelfBillingRuns runs,
    ITenantCalendar calendar,
    SupplierPortalContext context,
    ILogger<SelfBillingSchedulerHandler> logger) : IRequestHandler<RunDueSelfBillingCommand, int>
{
    /// <inheritdoc />
    public Task<int> Handle(RunDueSelfBillingCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return RunAsync(cancellationToken);
    }

    [LoggerMessage(EventId = 2611, Level = LogLevel.Warning, Message = "The scheduled self-billing of agreement {AgreementId} failed.")]
    private static partial void LogFailed(ILogger logger, Exception exception, Guid agreementId);

    private async Task<int> RunAsync(CancellationToken cancellationToken)
    {
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        _ = await agreements.ExpireDueAsync(today, cancellationToken).ConfigureAwait(false);
        var due = (await store.Agreements
                .ListAsync(a => a.Status == SelfBillingVocabulary.Active && a.NextRunOn != null && a.NextRunOn <= today, cancellationToken)
                .ConfigureAwait(false))
            .Where(a => !string.Equals(a.Frequency, SelfBillingVocabulary.Manual, StringComparison.Ordinal) && a.EffectiveFrom <= today && !(a.EffectiveTo < today))
            .OrderBy(a => a.NextRunOn)
            .Select(a => a.Id)
            .ToList();
        var generated = 0;
        foreach (var id in due)
        {
            try
            {
                if (await runs.RunScheduledAsync(id, today, cancellationToken).ConfigureAwait(false))
                {
                    generated++;
                }
            }
            catch (Exception failure) when (failure is Exceptions.RequestValidationException or DomainException)
            {
                context.UnitOfWork.DiscardChanges();
                LogFailed(logger, failure, id);
            }
        }

        return generated;
    }
}
