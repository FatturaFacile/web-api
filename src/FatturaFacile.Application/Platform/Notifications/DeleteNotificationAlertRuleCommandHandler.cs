// <copyright file="DeleteNotificationAlertRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="DeleteNotificationAlertRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="hits">The raised subjects.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class DeleteNotificationAlertRuleCommandHandler(IRepository<NotificationAlertRule> rules, IRepository<NotificationAlertHit> hits, IUnitOfWork unitOfWork) : IRequestHandler<DeleteNotificationAlertRuleCommand, Unit>
{
    /// <inheritdoc/>
    public Task<Unit> Handle(DeleteNotificationAlertRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<Unit> HandleCoreAsync(DeleteNotificationAlertRuleCommand request, CancellationToken cancellationToken)
    {
        var rule = await rules.GetByIdAsync(request.Id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For("Alert rule", request.Id.ToString());
        foreach (var hit in await hits.ListAsync(h => h.RuleId == request.Id, cancellationToken).ConfigureAwait(false))
        {
            hits.Remove(hit);
        }

        rules.Remove(rule);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return Unit.Value;
    }
}
