// <copyright file="SaveNotificationAlertRuleCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="SaveNotificationAlertRuleCommand"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="memberships">The members.</param>
/// <param name="tenant">The active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
/// <param name="mapper">The mapper.</param>
public sealed class SaveNotificationAlertRuleCommandHandler(IRepository<NotificationAlertRule> rules, IRepository<TenantMembership> memberships, ITenantProvider tenant, IUnitOfWork unitOfWork, IMapper mapper) : IRequestHandler<SaveNotificationAlertRuleCommand, NotificationAlertRuleDto>
{
    /// <inheritdoc/>
    public Task<NotificationAlertRuleDto> Handle(SaveNotificationAlertRuleCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<NotificationAlertRuleDto> HandleCoreAsync(SaveNotificationAlertRuleCommand request, CancellationToken cancellationToken)
    {
        NotificationAlertRule? rule = null;
        if (request.Id is { } id)
        {
            rule = await rules.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw EntityNotFoundException.For("Alert rule", id.ToString());
        }

        var recipients = request.RecipientUserIds?.Distinct().ToList() ?? [];
        if (recipients.Count > 0)
        {
            var tenantId = tenant.TenantId;
            var members = await memberships.CountAsync(m => m.TenantId == tenantId && recipients.Contains(m.UserId), cancellationToken).ConfigureAwait(false);
            if (members != recipients.Count)
            {
                throw new FieldRuleViolationException("unknown_recipient", "recipient_user_ids", "Every recipient must be a member of the company.");
            }
        }

        if (rule is null)
        {
            rule = new NotificationAlertRule();
            await rules.AddAsync(rule, cancellationToken).ConfigureAwait(false);
        }

        rule.Name = request.Name!;
        rule.Metric = request.Metric!;
        rule.Threshold = request.Threshold!.Value;
        rule.Currency = request.Currency?.ToUpperInvariant();
        rule.Category = request.Category ?? rule.Category;
        rule.RecipientsJson = JsonSerializer.Serialize(recipients);
        rule.IsActive = request.IsActive ?? rule.IsActive;
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return mapper.Map<NotificationAlertRuleDto>(rule);
    }
}
