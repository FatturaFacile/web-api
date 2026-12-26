// <copyright file="KpiPurchase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A supplier invoice with signed amounts in the accounting currency.</summary>
/// <param name="Id">The id.</param>
/// <param name="Number">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="SupplierId">The supplier id.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalAmount">The total amount.</param>
/// <param name="TotalPaid">The total paid.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="Net">The net.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Open">The open.</param>
public sealed record KpiPurchase(Guid Id, string Number, DateOnly Date, DateOnly DueDate, Guid SupplierId, string Currency, decimal TotalAmount, decimal TotalPaid, string PaymentStatus, decimal Net, decimal Tax, decimal Open);
