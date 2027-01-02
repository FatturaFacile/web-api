// <copyright file="TriggerSurveyCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.CustomerSatisfaction;

/// <summary>
/// Schedules the invitation of a reported event.
/// </summary>
/// <param name="contacts">The contacts.</param>
/// <param name="scheduler">The scheduler.</param>
/// <param name="views">The views.</param>
public sealed class TriggerSurveyCommandHandler(IRepository<Contact> contacts, SurveyScheduler scheduler, SurveyViews views)
    : IRequestHandler<TriggerSurveyCommand, SurveyTriggerResult>
{
    /// <inheritdoc/>
    public Task<SurveyTriggerResult> Handle(TriggerSurveyCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SurveyTriggerResult> HandleCoreAsync(TriggerSurveyCommand request, CancellationToken cancellationToken)
    {
        var customerId = request.CustomerId.GetValueOrDefault();
        if (!await contacts.AnyAsync(c => c.Id == customerId, cancellationToken).ConfigureAwait(false))
        {
            throw RequestValidationException.ForField("customer_id", "The selected customer id is invalid.");
        }

        var context = new SurveyTriggerContext(
            request.Event ?? string.Empty,
            customerId,
            request.SourceEntityType,
            request.SourceEntityId,
            request.Locale,
            request.Dimensions);
        var dispatch = await scheduler.ScheduleAsync(context, cancellationToken).ConfigureAwait(false);
        return new SurveyTriggerResult(dispatch is null ? null : (await views.DispatchesAsync([dispatch], cancellationToken).ConfigureAwait(false))[0]);
    }
}
