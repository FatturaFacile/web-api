// <copyright file="ListNotificationAlertRulesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Platform.Notifications;

/// <summary>Handles <see cref="ListNotificationAlertRulesQuery"/>.</summary>
/// <param name="rules">The rules.</param>
/// <param name="mapper">The mapper.</param>
public sealed class ListNotificationAlertRulesQueryHandler(IRepository<NotificationAlertRule> rules, IMapper mapper) : IRequestHandler<ListNotificationAlertRulesQuery, NotificationAlertRuleListDto>
{
    /// <inheritdoc/>
    public Task<NotificationAlertRuleListDto> Handle(ListNotificationAlertRulesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<NotificationAlertRuleListDto> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var rows = await rules.ListAsync(cancellationToken: cancellationToken).ConfigureAwait(false);
        return new NotificationAlertRuleListDto([.. rows.OrderBy(r => r.Name, StringComparer.Ordinal).Select(mapper.Map<NotificationAlertRuleDto>)], NotificationAlertMetrics.All);
    }
}
