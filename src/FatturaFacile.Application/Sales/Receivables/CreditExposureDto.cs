// <copyright file="CreditExposureDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// The credit exposure of a customer.
/// </summary>
/// <param name="OpenInvoices">The open receivables.</param>
/// <param name="UnbilledDeliveryNotes">The issued delivery notes not yet invoiced.</param>
/// <param name="ConfirmedOrders">The confirmed orders not yet delivered.</param>
/// <param name="UnreconciledPayments">The payments not yet allocated.</param>
/// <param name="TotalExposure">The total exposure.</param>
/// <param name="OverdueAmount">The overdue amount.</param>
/// <param name="OverdueItems">The number of overdue open items.</param>
/// <param name="MaxDaysPastDue">The days of the oldest overdue open item.</param>
public sealed record CreditExposureDto(
    [property: FixedScaleDecimal(2)] decimal OpenInvoices,
    [property: FixedScaleDecimal(2)] decimal UnbilledDeliveryNotes,
    [property: FixedScaleDecimal(2)] decimal ConfirmedOrders,
    [property: FixedScaleDecimal(2)] decimal UnreconciledPayments,
    [property: FixedScaleDecimal(2)] decimal TotalExposure,
    [property: FixedScaleDecimal(2)] decimal OverdueAmount,
    int OverdueItems,
    int MaxDaysPastDue);
