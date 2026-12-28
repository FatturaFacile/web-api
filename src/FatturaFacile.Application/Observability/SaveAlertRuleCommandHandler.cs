// <copyright file="SaveAlertRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="SaveAlertRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
/// <param name="mediator">Reads the saved rule back.</param>
public sealed class SaveAlertRuleCommandHandler(IRepository<AlertRule> rules, IUnitOfWork unitOfWork, IDateTimeProvider clock, ISender mediator)
    : IRequestHandler<SaveAlertRuleCommand, AlertRuleDto>
{
    /// <inheritdoc/>
    public Task<AlertRuleDto> Handle(SaveAlertRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<AlertRuleDto> HandleCoreAsync(SaveAlertRuleCommand request, CancellationToken cancellationToken)
    {
        AlertRule rule;
        if (request.Id is { } id)
        {
            var found = await rules.ListAsync(r => r.Id == id, cancellationToken).ConfigureAwait(false);
            rule = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("AlertRule", id);
            rules.Update(rule);
        }
        else
        {
            rule = new AlertRule { CreatedAt = clock.UtcNow };
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        rule.Name = request.Name!.Trim();
        rule.Metric = request.Metric!;
        rule.Operator = request.Operator!;
        rule.Threshold = request.Threshold!.Value;
        rule.WindowMinutes = request.WindowMinutes!.Value;
        rule.Severity = request.Severity!;
        rule.CooldownMinutes = request.CooldownMinutes!.Value;
        rule.Component = request.Component;
        rule.RunbookId = request.RunbookId;
        rule.TenantId = request.TenantId;
        rule.ConsecutiveBreaches = request.ConsecutiveBreaches ?? rule.ConsecutiveBreaches;
        rule.Enabled = request.Enabled ?? rule.Enabled;
        rule.ChannelsJson = request.Channels is null ? rule.ChannelsJson : JsonSerializer.Serialize(request.Channels);
        rule.BreachCount = 0;
        rule.UpdatedAt = clock.UtcNow;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return await mediator.Send(new GetAlertRuleQuery(rule.Id), cancellationToken).ConfigureAwait(false);
    }
}
