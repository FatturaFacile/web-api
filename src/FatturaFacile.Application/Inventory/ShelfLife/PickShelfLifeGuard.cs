// <copyright file="PickShelfLifeGuard.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Stops a pick that breaks a shelf-life or first-expired-first-out rule unless a manager authorises the exception (the legacy
/// "PickShelfLifeService::confirm"). Every authorised exception is written to the immutable override log in the unit of work of the pick.
/// </summary>
/// <param name="evaluator">The evaluation of a pick.</param>
/// <param name="authorizer">The manager check of an override.</param>
/// <param name="logs">The override log.</param>
/// <param name="items">The stock items.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
public sealed class PickShelfLifeGuard(
    PickShelfLifeEvaluator evaluator,
    ShelfLifeOverrideAuthorizer authorizer,
    IRepository<AllocationOverrideLog> logs,
    IRepository<StockItem> items,
    ICurrentUserService currentUser,
    IDateTimeProvider clock)
{
    /// <summary>
    /// The reason code used when the one that came is unknown.
    /// </summary>
    public const string DefaultReasonCode = "manager_exception";

    /// <summary>
    /// Checks a pick and, when it breaks a rule, requires and logs the override.
    /// </summary>
    /// <param name="line">The pick line.</param>
    /// <param name="quantity">The quantity that is picked; nothing is checked for a zero pick.</param>
    /// <param name="shelfLifeOverride">The override that came with the pick, if any.</param>
    /// <param name="caller">The sales channel of the sale and the address of the caller.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the pick may go on.</returns>
    /// <exception cref="ShelfLifeViolationException">The pick breaks a rule and no authorised override came with it.</exception>
    public Task EnforceAsync(StockPickLine line, decimal quantity, ShelfLifeOverrideInput? shelfLifeOverride, (string? SalesChannel, string? IpAddress) caller, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(line);
        return EnforceCoreAsync(line, quantity, shelfLifeOverride, caller, cancellationToken);
    }

    private static bool Missing(ShelfLifeOverrideInput? input) =>
        input is null || string.IsNullOrEmpty(input.ReasonCode) || string.IsNullOrWhiteSpace(input.JustificationNotes);

    private async Task EnforceCoreAsync(StockPickLine line, decimal quantity, ShelfLifeOverrideInput? input, (string? SalesChannel, string? IpAddress) caller, CancellationToken cancellationToken)
    {
        if (quantity <= 0m)
        {
            return;
        }

        var evaluation = await evaluator.EvaluateAsync(line, caller.SalesChannel, shipmentDate: null, cancellationToken).ConfigureAwait(false);
        if (evaluation.Violations.Count == 0)
        {
            return;
        }

        if (Missing(input))
        {
            throw string.Equals(evaluation.Severity, CustomerShelfLifeRule.HardBlock, StringComparison.Ordinal)
                ? ShelfLifeViolationException.Blocked(evaluation)
                : ShelfLifeViolationException.ConfirmationRequired(evaluation);
        }

        var manager = await authorizer.AuthorizeAsync(input!, cancellationToken).ConfigureAwait(false);
        await RecordAsync(line, evaluation, input!, (manager, caller.IpAddress), cancellationToken).ConfigureAwait(false);
    }

    private async Task RecordAsync(StockPickLine line, PickShelfLifeEvaluation evaluation, ShelfLifeOverrideInput input, (Guid Manager, string? IpAddress) who, CancellationToken cancellationToken)
    {
        var reason = AllocationOverrideLog.ReasonCodes.Contains(input.ReasonCode!, StringComparer.Ordinal) ? input.ReasonCode! : DefaultReasonCode;
        var item = await items.GetByIdAsync(line.StockItemId, cancellationToken).ConfigureAwait(false);
        foreach (var violation in evaluation.Violations)
        {
            var log = new AllocationOverrideLog(violation.Type, violation.Severity, reason, input.JustificationNotes!.Trim(), who.Manager, clock.UtcNow);
            log.ReferToDocuments(evaluation.Context.SalesOrderId, salesOrderLineId: null, line.StockPickListId, line.Id);
            log.ReferToStock(line.StockItemId, item?.ProductId, line.LotId, evaluation.RecommendedLot?.LotId);
            log.Measure(evaluation.SelectedLot?.RemainingDays, evaluation.SelectedLot?.ResidualPercent, evaluation.Requirement.MinResidualDays, evaluation.Requirement.MinResidualPercent);
            log.Request(currentUser.UserId, who.IpAddress);
            await logs.AddAsync(log, cancellationToken).ConfigureAwait(false);
        }
    }
}
