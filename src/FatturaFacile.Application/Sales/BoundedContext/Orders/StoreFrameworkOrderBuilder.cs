// <copyright file="StoreFrameworkOrderBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales.BoundedContext;

namespace FatturaFacile.Application.Sales.BoundedContext.Orders;

/// <summary>
/// Builds a framework agreement or a sales order (Laravel "ProcessSalesOrderAndCallOffHandler"): a framework agreement opens a
/// ceiling; a sales order computes the availability (ATP and CTP), the reservation, the shipment and the backorder, and when it
/// is a call-off it consumes the ceiling of its framework agreement inside its validity window.
/// </summary>
/// <param name="orders">The order repository.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class StoreFrameworkOrderBuilder(IRepository<SbcFrameworkOrder> orders, ITenantCalendar calendar)
    : ISbcRecordBuilder<StoreFrameworkOrderCommand, SbcFrameworkOrder>
{
    /// <summary>
    /// The kind of a framework agreement.
    /// </summary>
    public const string FrameworkAgreement = "framework_agreement";

    /// <summary>
    /// The code of the refusal of a call-off outside the validity window of its framework agreement.
    /// </summary>
    public const string ExpiredCode = "framework_agreement_expired";

    /// <summary>
    /// The code of the refusal of a call-off above the remaining ceiling.
    /// </summary>
    public const string CeilingExceededCode = "framework_agreement_ceiling_exceeded";

    private const string SalesOrder = "sales_order";
    private const string Active = "active";
    private const decimal DefaultRequested = 10m;
    private const decimal DefaultAtp = 8m;
    private const decimal DefaultCtp = 4m;

    /// <inheritdoc/>
    public Task<SbcFrameworkOrder> BuildAsync(StoreFrameworkOrderCommand command, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(command);
        return BuildCoreAsync(command, cancellationToken);
    }

    private static string Plain(decimal value) => value.ToString("0.####", CultureInfo.InvariantCulture);

    private static decimal Quantity(decimal value) => SbcMoney.Round(value, 3);

    private static string FulfillmentOf(decimal backorder, decimal shipped)
    {
        var open = shipped > 0m ? "partial_shipped" : "backordered";
        return backorder <= 0m ? "fulfilled" : open;
    }

    private async Task<SbcFrameworkOrder> BuildCoreAsync(StoreFrameworkOrderCommand command, CancellationToken cancellationToken)
    {
        var currency = (command.Currency.Value ?? "CHF").ToUpperInvariant();
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var lines = SbcJson.Raw(command.Lines.Value) ?? "[]";
        if (string.Equals(command.OrderKind.Value, FrameworkAgreement, StringComparison.Ordinal))
        {
            var ceiling = SbcMoney.ToCents(SbcMoney.Normalize(command.CeilingAmount.Value ?? 0m));
            return new SbcFrameworkOrder
            {
                DossierId = command.DossierId.Value,
                OrderNumber = command.OrderNumber.Value ?? SbcCodes.Next("FA-", 6),
                OrderKind = FrameworkAgreement,
                Currency = currency,
                CeilingAmount = ceiling,
                ReleasedAmount = 0m,
                RemainingCeiling = ceiling,
                ValidFrom = command.ValidFrom.Value ?? today,
                ValidTo = command.ValidTo.Value ?? today.AddYears(1),
                FulfillmentStatus = Active,
                Lines = lines,
            };
        }

        var requested = command.RequestedQty.Value ?? DefaultRequested;
        var atp = command.AtpQty.Value ?? DefaultAtp;
        var ctp = command.CtpQty.Value ?? DefaultCtp;
        var shipped = command.ShippedQty.Value ?? Math.Min(requested, atp);
        var backorder = Math.Max(0m, requested - shipped);
        var total = SbcMoney.ToCents(SbcMoney.Normalize(command.TotalAmount.Value ?? 0m));
        if (command.FrameworkOrderId.Value is { } frameworkId)
        {
            await CallOffAsync(frameworkId, total, today, cancellationToken).ConfigureAwait(false);
        }

        return new SbcFrameworkOrder
        {
            FrameworkOrderId = command.FrameworkOrderId.Value,
            DossierId = command.DossierId.Value,
            QuoteId = command.QuoteId.Value,
            OrderNumber = command.OrderNumber.Value ?? SbcCodes.Next("SO-", 6),
            OrderKind = SalesOrder,
            Currency = currency,
            AtpQty = Quantity(atp),
            CtpQty = Quantity(ctp),
            RequestedQty = Quantity(requested),
            ReservedStockQty = Quantity(Math.Min(requested, atp + ctp)),
            ShippedQty = Quantity(shipped),
            BackorderQty = Quantity(backorder),
            TotalAmount = total,
            FulfillmentStatus = FulfillmentOf(backorder, shipped),
            Lines = lines,
        };
    }

    private async Task CallOffAsync(Guid frameworkId, decimal amount, DateOnly today, CancellationToken cancellationToken)
    {
        var framework = await orders.GetByIdAsync(frameworkId, cancellationToken).ConfigureAwait(false);
        if (framework is null || !string.Equals(framework.OrderKind, FrameworkAgreement, StringComparison.Ordinal))
        {
            throw EntityNotFoundException.For(nameof(SbcFrameworkOrder), frameworkId);
        }

        if ((framework.ValidFrom is { } from && today < from) || (framework.ValidTo is { } to && today > to))
        {
            throw new BusinessRuleViolationException(ExpiredCode, $"Framework agreement [{framework.OrderNumber}] is outside its validity window.");
        }

        if (amount > framework.RemainingCeiling)
        {
            throw new BusinessRuleViolationException(
                CeilingExceededCode,
                $"Framework agreement [{framework.OrderNumber}] remaining ceiling ({Plain(framework.RemainingCeiling)}) is below requested call-off ({Plain(amount)}).");
        }

        framework.RegisterCallOff(amount);
        orders.Update(framework);
    }
}
