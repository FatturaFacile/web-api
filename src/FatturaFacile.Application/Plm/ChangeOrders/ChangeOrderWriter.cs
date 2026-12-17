// <copyright file="ChangeOrderWriter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Copies the sent fields to a change order.</summary>
public static class ChangeOrderWriter
{
    /// <summary>Applies the form.</summary>
    /// <param name="order">The order.</param>
    /// <param name="form">The form.</param>
    public static void Apply(ChangeOrder order, ChangeOrderFields form)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(form);
        order.Code = form.Code.Or(order.Code)!;
        order.Title = form.Title.Or(order.Title)!;
        order.Reason = form.Reason.Or(order.Reason)!;
        order.ChangeType = form.ChangeType.Or(order.ChangeType)!;
        order.Priority = form.Priority.Or(order.Priority)!;
        order.ChangeReason = form.ChangeReason.Or(order.ChangeReason)!;
        order.IsSafetyImmediateCutover = form.IsSafetyImmediateCutover.Or(order.IsSafetyImmediateCutover) ?? false;
        order.ExistingStockDispositionRule = form.ExistingStockDispositionRule.Or(order.ExistingStockDispositionRule)!;
        order.EffectiveDateOrLotCutover = form.EffectiveDateOrLotCutover.Or(order.EffectiveDateOrLotCutover);
        order.LotSerialCutoverCode = form.LotSerialCutoverCode.Or(order.LotSerialCutoverCode);
        order.EffectiveDate = form.EffectiveDate.Or(order.EffectiveDate);
        order.Notes = form.Notes.Or(order.Notes);
    }
}
