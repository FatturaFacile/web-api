// <copyright file="EnqueueSemiAnnualSurveysCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.CustomerSatisfaction;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Reports the semi-annual event of every active account that has not had one for 180 days.
/// </summary>
/// <param name="templates">The rules.</param>
/// <param name="dispatches">The invitations.</param>
/// <param name="accounts">The accounts.</param>
/// <param name="scheduler">The scheduler.</param>
/// <param name="clock">The clock.</param>
public sealed class EnqueueSemiAnnualSurveysCommandHandler(
    IRepository<SurveyTemplate> templates,
    IRepository<SurveyDispatch> dispatches,
    IRepository<CrmAccount> accounts,
    SurveyScheduler scheduler,
    IDateTimeProvider clock)
    : IRequestHandler<EnqueueSemiAnnualSurveysCommand, int>
{
    private const int IntervalDays = 180;

    /// <inheritdoc/>
    public Task<int> Handle(EnqueueSemiAnnualSurveysCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<int> HandleCoreAsync(CancellationToken cancellationToken)
    {
        if (!await templates.AnyAsync(t => t.TriggerEvent == SurveyVocabulary.SemiAnnualActiveClient && t.IsActive, cancellationToken).ConfigureAwait(false))
        {
            return 0;
        }

        var since = clock.UtcNow.AddDays(-IntervalDays);
        var recent = (await dispatches
                .ListAsync(d => d.TriggerEvent == SurveyVocabulary.SemiAnnualActiveClient && d.CreatedAt >= since, cancellationToken)
                .ConfigureAwait(false))
            .Select(d => d.CustomerId)
            .ToHashSet();
        var active = await accounts
            .ListAsync(a => a.Status == CrmAccountStatuses.Active && a.ContactId != null, cancellationToken)
            .ConfigureAwait(false);
        var scheduled = 0;
        foreach (var account in active)
        {
            var customerId = account.ContactId.GetValueOrDefault();
            if (!recent.Add(customerId))
            {
                continue;
            }

            var context = new SurveyTriggerContext(
                SurveyVocabulary.SemiAnnualActiveClient,
                customerId,
                "crm_account",
                SourceEntityId: null,
                Locale: null,
                new SurveyEventFacts { CustomerTier = account.Tier });
            scheduled += await scheduler.ScheduleAsync(context, cancellationToken).ConfigureAwait(false) is null ? 0 : 1;
        }

        return scheduled;
    }
}
