// <copyright file="CustomerCreditEvaluator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Receivables;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit profile of a customer and the credit check of an order (Laravel "CustomerCreditService"): evaluates the open
/// receivables, the committed orders and the overdue invoices against the credit limit, and checks an order before it is
/// confirmed.
/// </summary>
/// <param name="profiles">The credit profiles.</param>
/// <param name="figures">The figures of the evaluation.</param>
/// <param name="catalog">The credit limits.</param>
/// <param name="enforcement">The credit policy.</param>
/// <param name="settings">The credit settings of the tenant.</param>
/// <param name="clock">The clock.</param>
public sealed class CustomerCreditEvaluator(
    CreditProfiles profiles,
    CreditFigures figures,
    CreditLimitCatalog catalog,
    CreditEnforcement enforcement,
    ReceivablesSettings settings,
    IDateTimeProvider clock)
{
    private const string OnHoldReason = "The customer is on credit hold.";

    /// <summary>
    /// Evaluates the credit of a customer and stores the figures and the verdict on its profile, creating the profile when
    /// the customer has none.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="excludeOrderId">An order to leave out of the committed orders (the one being checked).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The saved profile.</returns>
    public Task<CustomerCreditProfile> EvaluateAsync(Guid customerId, Guid? excludeOrderId, CancellationToken cancellationToken) =>
        EvaluateCoreAsync(customerId, excludeOrderId, persist: true, cancellationToken);

    /// <summary>
    /// Sets the credit limit of the profile of a customer and evaluates the credit again.
    /// </summary>
    /// <param name="customerId">The customer.</param>
    /// <param name="newLimit">The new limit.</param>
    /// <param name="userId">The user who changes it.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The profile after the evaluation.</returns>
    public async Task<CustomerCreditProfile> UpdateCreditLimitAsync(Guid customerId, decimal newLimit, Guid? userId, CancellationToken cancellationToken)
    {
        var profile = await profiles.GetOrCreateAsync(customerId, cancellationToken).ConfigureAwait(false);
        profile.SetLimit(ReceivablesMath.Round(newLimit), userId);
        await profiles.SaveAsync(profile, cancellationToken).ConfigureAwait(false);
        return await EvaluateAsync(customerId, excludeOrderId: null, cancellationToken).ConfigureAwait(false);
    }

    /// <summary>
    /// Checks the credit of a customer for an order before it is confirmed.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The verdict; nothing is changed on the order.</returns>
    public Task<OrderCreditCheck> CheckOrderAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return CheckOrderCoreAsync(order, cancellationToken);
    }

    private static CreditEvaluation Evaluate(decimal limit, decimal exposure, decimal overdue, int maxDays, int? blockAfter)
    {
        var blocked = blockAfter is { } days && maxDays > days;
        var overLimit = limit > 0m && exposure > limit;
        return (blocked, overLimit, overdue > 0m) switch
        {
            (true, _, _) => Verdict(exposure, overdue, maxDays, CreditStatuses.Blocked, CreditStatuses.RiskCritical, $"The customer has invoices {maxDays.ToString(CultureInfo.InvariantCulture)} days overdue, above the limit of {blockAfter!.Value.ToString(CultureInfo.InvariantCulture)} days."),
            (_, true, _) => Verdict(exposure, overdue, maxDays, CreditStatuses.Hold, CreditStatuses.RiskHigh, $"The exposure {ReceivablesText.Money(exposure)} exceeds the credit limit {ReceivablesText.Money(limit)}."),
            (_, _, true) => Verdict(exposure, overdue, maxDays, CreditStatuses.Warning, CreditStatuses.RiskMedium, reason: null),
            _ => Verdict(exposure, overdue, maxDays, CreditStatuses.Good, CreditStatuses.RiskLow, reason: null),
        };
    }

    private static CreditEvaluation Verdict(decimal exposure, decimal overdue, int maxDays, string status, string risk, string? reason) =>
        new(0m, 0m, exposure, overdue, 0, maxDays, status, risk, reason is not null, reason);

    private static string? ReasonOf(CustomerCreditProfile profile, SalesOrder order, decimal projected)
    {
        var overLimit = profile.CreditLimit > 0m && projected > profile.CreditLimit;
        return (profile.IsCreditHold, overLimit) switch
        {
            (true, _) => profile.HoldReason ?? OnHoldReason,
            (_, true) => $"The order of {ReceivablesText.Money(order.TotalGross)} brings the exposure to {ReceivablesText.Money(projected)}, above the credit limit {ReceivablesText.Money(profile.CreditLimit)}.",
            _ => null,
        };
    }

    private static string StatusOf(string? reason, string mode) => (reason is null, string.Equals(mode, CreditStatuses.ModeWarn, StringComparison.Ordinal)) switch
    {
        (true, _) => CreditStatuses.OrderApproved,
        (_, true) => CreditStatuses.OrderWarning,
        _ => CreditStatuses.OrderOnHold,
    };

    private static string StatusOfDecision(CreditDecision decision, string? reason, string mode) =>
        (reason is null, decision.Blocks && string.Equals(mode, CreditStatuses.ModeBlock, StringComparison.Ordinal)) switch
        {
            (true, _) => CreditStatuses.OrderApproved,
            (_, true) => CreditStatuses.OrderOnHold,
            _ => CreditStatuses.OrderWarning,
        };

    private async Task<CustomerCreditProfile> EvaluateCoreAsync(Guid customerId, Guid? excludeOrderId, bool persist, CancellationToken cancellationToken)
    {
        var profile = persist
            ? await profiles.GetOrCreateAsync(customerId, cancellationToken).ConfigureAwait(false)
            : await profiles.GetOrStageAsync(customerId, cancellationToken).ConfigureAwait(false);
        var used = await figures.OpenReceivablesAsync(customerId, cancellationToken).ConfigureAwait(false);
        var pending = await figures.CommittedOrdersAsync(customerId, excludeOrderId, cancellationToken).ConfigureAwait(false);
        var (overdue, count, maxDays) = await figures.OverdueAsync(customerId, persist, cancellationToken).ConfigureAwait(false);
        var blockAfter = await settings.BlockOverdueDaysAsync(cancellationToken).ConfigureAwait(false);
        var exposure = ReceivablesMath.Round(used + pending);
        var evaluation = Evaluate(profile.CreditLimit, exposure, overdue, maxDays, blockAfter) with
        {
            UsedCredit = used,
            PendingOrders = pending,
            OverdueCount = count,
        };
        profile.ApplyEvaluation(evaluation, clock.UtcNow);
        if (persist)
        {
            await profiles.SaveAsync(profile, cancellationToken).ConfigureAwait(false);
        }

        return profile;
    }

    private async Task<OrderCreditCheck> CheckOrderCoreAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        var mode = await settings.CreditCheckModeAsync(cancellationToken).ConfigureAwait(false);
        if (string.Equals(mode, CreditStatuses.ModeOff, StringComparison.Ordinal))
        {
            return new OrderCreditCheck(Approved: true, SalesOrder.CreditNotChecked, Reason: null, 0m, 0m);
        }

        var profile = await EvaluateCoreAsync(order.ContactId, order.Id, persist: false, cancellationToken).ConfigureAwait(false);
        var projected = ReceivablesMath.Round(profile.TotalExposure + order.TotalGross);
        var reason = ReasonOf(profile, order, projected);
        var status = StatusOf(reason, mode);
        var limit = profile.CreditLimit;
        if (await catalog.EffectiveAsync(order.ContactId, date: null, cancellationToken).ConfigureAwait(false) is not null)
        {
            var decision = await enforcement.EvaluateAsync(order.ContactId, CreditScope.Order, order.TotalGross, order.Id, profile, cancellationToken).ConfigureAwait(false);
            reason = decision.Outcome == CreditOutcome.Ok ? null : decision.Reason;
            projected = decision.Exposure;
            limit = decision.Limit;
            status = StatusOfDecision(decision, reason, mode);
        }

        return new OrderCreditCheck(!string.Equals(status, CreditStatuses.OrderOnHold, StringComparison.Ordinal), status, reason, projected, limit);
    }
}
