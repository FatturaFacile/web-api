// <copyright file="BlanketAgreementBalance.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// The balance of a blanket agreement (Laravel "BlanketAgreementService::refreshExhaustion", "isExhausted" and
/// "restoreBalance"): an agreement whose balance is used up becomes exhausted, and cancelling a call-off order gives the
/// undelivered quantity back, which returns an exhausted agreement to active once it has balance again.
/// </summary>
/// <param name="agreements">The agreement repository.</param>
/// <param name="agreementLines">The agreement line repository.</param>
/// <param name="orderItems">The order line repository.</param>
/// <param name="events">The document timeline.</param>
public sealed class BlanketAgreementBalance(
    IRepository<BlanketAgreement> agreements,
    IRepository<BlanketAgreementLine> agreementLines,
    IRepository<SalesOrderItem> orderItems,
    IDocumentEventRecorder events)
{
    /// <summary>
    /// Determines whether the whole committed balance of an agreement was called off: the committed amount of a value based
    /// agreement, every line quantity of a quantity based one.
    /// </summary>
    /// <param name="agreement">The agreement.</param>
    /// <param name="lines">The lines of the agreement.</param>
    /// <returns><see langword="true"/> when nothing is left to call off.</returns>
    public static bool IsExhausted(BlanketAgreement agreement, IReadOnlyList<BlanketAgreementLine> lines)
    {
        ArgumentNullException.ThrowIfNull(agreement);
        ArgumentNullException.ThrowIfNull(lines);
        return string.Equals(agreement.AgreementType, BlanketAgreementTypes.ValueBased, StringComparison.Ordinal)
            ? agreement.TotalCommittedAmount > 0m && agreement.TotalCalledOffAmount >= agreement.TotalCommittedAmount
            : lines.Count > 0 && lines.All(line => line.CalledOffQuantity >= line.TargetQuantity);
    }

    /// <summary>
    /// Gives the undelivered quantity of a cancelled call-off order back to its agreement; nothing is saved. Any other order is
    /// left alone.
    /// </summary>
    /// <param name="order">The cancelled order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the changes are tracked.</returns>
    public Task RestoreAsync(SalesOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return order.IsCallOff ? RestoreCoreAsync(order, order.BlanketAgreementId!.Value, cancellationToken) : Task.CompletedTask;
    }

    private async Task RestoreCoreAsync(SalesOrder order, Guid agreementId, CancellationToken cancellationToken)
    {
        var agreement = await agreements.GetByIdAsync(agreementId, cancellationToken).ConfigureAwait(false);
        if (agreement is null)
        {
            return;
        }

        var stored = await agreementLines.ListAsync(l => l.BlanketAgreementId == agreementId, cancellationToken).ConfigureAwait(false);
        var items = await orderItems.ListAsync(i => i.SalesOrderId == order.Id && i.BlanketAgreementLineId != null, cancellationToken).ConfigureAwait(false);
        foreach (var item in items)
        {
            var open = BlanketAgreementMath.Truncate(item.Quantity - item.QuantityDelivered);
            var line = stored.FirstOrDefault(l => l.Id == item.BlanketAgreementLineId);
            if (open <= 0m || line is null)
            {
                continue;
            }

            var amount = BlanketAgreementMath.Truncate(open * line.NetUnitPrice);
            line.RestoreCalledOff(open, amount);
            agreementLines.Update(line);
            agreement.RestoreCalledOff(amount);
            await events.RecordAsync(
                DocumentTypes.SalesOrder,
                order.Id,
                "call_off_balance_restored",
                new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["blanket_agreement_id"] = agreement.Id,
                    ["line_id"] = line.Id,
                    ["quantity"] = open,
                    ["amount"] = amount,
                },
                cancellationToken).ConfigureAwait(false);
        }

        if (string.Equals(agreement.Status, BlanketAgreementStatuses.Exhausted, StringComparison.Ordinal) && !IsExhausted(agreement, stored))
        {
            agreement.ResumeFromExhausted();
        }

        agreements.Update(agreement);
    }
}
