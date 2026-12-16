// <copyright file="LeaseMeasurement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaseAccounting;

namespace FatturaFacile.Application.LeaseAccounting.Measurement;

/// <summary>The initial measurement of a lease; the rows are not saved yet.</summary>
/// <param name="DiscountRatePercent">The discount rate.</param>
/// <param name="PaymentAmount">The payment of the first period.</param>
/// <param name="Liability">The lease liability.</param>
/// <param name="RightOfUse">The right-of-use asset.</param>
/// <param name="TotalUndiscounted">The undiscounted payments.</param>
/// <param name="EndPeriodNumber">The last month.</param>
/// <param name="Lines">The monthly schedule.</param>
public sealed record LeaseMeasurement(
    decimal DiscountRatePercent,
    decimal PaymentAmount,
    decimal Liability,
    decimal RightOfUse,
    decimal TotalUndiscounted,
    int EndPeriodNumber,
    IReadOnlyList<LeaseScheduleLine> Lines);
