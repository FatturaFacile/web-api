// <copyright file="KpiSale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>A sales invoice with signed amounts in the accounting currency.</summary>
/// <param name="Id">The id.</param>
/// <param name="Number">The number.</param>
/// <param name="Date">The date.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="ContactId">The contact id.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="Sign">The sign.</param>
/// <param name="TotalNet">The total net.</param>
/// <param name="TotalGross">The total gross.</param>
/// <param name="TotalPaid">The total paid.</param>
/// <param name="PaymentStatus">The payment status.</param>
/// <param name="Jurisdiction">The jurisdiction.</param>
/// <param name="Net">The net.</param>
/// <param name="Tax">The tax.</param>
/// <param name="Open">The open.</param>
public sealed record KpiSale(Guid Id, string Number, DateOnly Date, DateOnly DueDate, Guid ContactId, string Currency, decimal ExchangeRate, decimal Sign, decimal TotalNet, decimal TotalGross, decimal TotalPaid, string PaymentStatus, string Jurisdiction, decimal Net, decimal Tax, decimal Open);
