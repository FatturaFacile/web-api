// <copyright file="DeleteAlertRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Observability;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Observability;

/// <summary>Handles <see cref="DeleteAlertRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="incidents">The incidents.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="clock">The clock.</param>
public sealed class DeleteAlertRuleCommandHandler(IRepository<AlertRule> rules, IRepository<AlertIncident> incidents, IUnitOfWork unitOfWork, IDateTimeProvider clock)
    : IRequestHandler<DeleteAlertRuleCommand>
{
    /// <inheritdoc/>
    public Task Handle(DeleteAlertRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task HandleCoreAsync(DeleteAlertRuleCommand request, CancellationToken cancellationToken)
    {
        var found = await rules.ListAsync(r => r.Id == request.Id, cancellationToken).ConfigureAwait(false);
        var rule = found.Count > 0 ? found[0] : throw EntityNotFoundException.For("AlertRule", request.Id);
        var open = await incidents.ListAsync(i => i.RuleId == request.Id && i.Status != IncidentStatuses.Resolved, cancellationToken).ConfigureAwait(false);
        foreach (var incident in open)
        {
            // Nothing would ever resolve them again.
            incident.Status = IncidentStatuses.Resolved;
            incident.ResolvedAt = clock.UtcNow;
            incidents.Update(incident);
        }

        rule.Enabled = false;
        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
