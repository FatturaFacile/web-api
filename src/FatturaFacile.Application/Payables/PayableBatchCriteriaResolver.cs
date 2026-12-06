// <copyright file="PayableBatchCriteriaResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.Sales.Receivables;

namespace FatturaFacile.Application.Payables;

/// <summary>
/// Turns the validated body of a batch request into the criteria of the planner (Laravel
/// "PayablesBatchCriteriaRequest::criteria"): the currency defaults to the one of the tenant and the batch is paid today.
/// </summary>
/// <param name="settings">The settings of the tenant.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class PayableBatchCriteriaResolver(ReceivablesSettings settings, ITenantCalendar calendar)
{
    /// <summary>
    /// Resolves the criteria.
    /// </summary>
    /// <param name="input">The validated body.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The criteria.</returns>
    public Task<PayableBatchCriteria> ResolveAsync(PayableBatchCriteriaInput input, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(input);
        return ResolveCoreAsync(input, cancellationToken);
    }

    private static List<Guid>? Ids(Optional<IReadOnlyList<string>?> list) =>
        list.Value is null ? null : [.. list.Value.Select(id => PayableInputs.Id(id)!.Value)];

    private async Task<PayableBatchCriteria> ResolveCoreAsync(PayableBatchCriteriaInput input, CancellationToken cancellationToken)
    {
        var asked = PayableInputs.Text(input.Currency.Value);
        var currency = (asked ?? await settings.DefaultCurrencyAsync(cancellationToken).ConfigureAwait(false)).ToUpperInvariant();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return new PayableBatchCriteria(
            currency,
            PayableInputs.Day(input.CutoffDate.Value)!.Value,
            today,
            input.PrioritizeSkonto.Value == true,
            input.SupplierId.Value is { } supplier ? [supplier] : null,
            Ids(input.ItemIds),
            Ids(input.SetOffIds));
    }
}
