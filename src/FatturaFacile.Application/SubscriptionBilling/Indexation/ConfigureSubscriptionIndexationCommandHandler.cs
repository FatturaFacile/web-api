// <copyright file="ConfigureSubscriptionIndexationCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Indexation;

/// <summary>
/// Handles <see cref="ConfigureSubscriptionIndexationCommand"/> (Laravel "IndexationService::configure").
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ConfigureSubscriptionIndexationCommandHandler(IRepository<Subscription> subscriptions, IUnitOfWork unitOfWork)
    : IRequestHandler<ConfigureSubscriptionIndexationCommand, IndexationClauseDto>
{
    /// <inheritdoc/>
    public Task<IndexationClauseDto> Handle(ConfigureSubscriptionIndexationCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private static DateOnly MonthStart(string? month, DateOnly fallback) =>
        month is null
            ? new DateOnly(fallback.Year, fallback.Month, 1)
            : DateOnly.ParseExact(month + "-01", "yyyy-MM-dd", CultureInfo.InvariantCulture);

    private async Task<IndexationClauseDto> HandleCoreAsync(ConfigureSubscriptionIndexationCommand command, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.SubscriptionNotFound();
        subscription.ConfigureIndexation(
            command.IndexationType.Value,
            command.IndexationRatioPct.Value ?? 100m,
            command.IndexationCapPct.Value,
            MonthStart(command.IndexationBaseMonth.Value, subscription.StartDate),
            command.NextIndexationDate.Value ?? subscription.StartDate.AddYears(1));
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return new IndexationClauseDto(
            subscription.Id,
            subscription.IndexationType,
            SubscriptionMoney.Round2(subscription.IndexationRatioPercent),
            subscription.IndexationCapPercent,
            subscription.IndexationBaseMonth,
            subscription.NextIndexationDate);
    }
}
