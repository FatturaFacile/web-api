// <copyright file="KpiOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A sales order with its open value and delivery state.</summary>
/// <param name="Id">The id.</param>
/// <param name="Number">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="RequestedDeliveryDate">The requested delivery date.</param>
/// <param name="ContactId">The contact id.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="Status">The status.</param>
/// <param name="DeliveredPercentage">The delivered percentage.</param>
/// <param name="UpdatedOn">The updated on.</param>
/// <param name="OpenValue">The open value.</param>
public sealed record KpiOrder(Guid Id, string Number, DateOnly Date, DateOnly? RequestedDeliveryDate, Guid ContactId, string Currency, decimal TotalNet, string Status, decimal DeliveredPercentage, DateOnly UpdatedOn, decimal OpenValue);
