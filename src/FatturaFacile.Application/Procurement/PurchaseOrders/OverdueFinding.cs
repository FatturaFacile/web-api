// <copyright file="OverdueFinding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// An order found late by <see cref="OverdueOrderCalculator"/>.
/// </summary>
/// <param name="Order">The order.</param>
/// <param name="DaysOverdue">The days of the longest delay among the open lines.</param>
/// <param name="LineIds">The lines that are late.</param>
/// <param name="NextReminderDue">Whether the interval since the last reminder elapsed.</param>
public sealed record OverdueFinding(PurchaseOrder Order, int DaysOverdue, IReadOnlyList<Guid> LineIds, bool NextReminderDue);
