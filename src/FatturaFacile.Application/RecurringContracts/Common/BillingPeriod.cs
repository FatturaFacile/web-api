// <copyright file="BillingPeriod.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RecurringContracts.Common;

/// <summary>
/// One billing cycle of a recurring contract.
/// </summary>
/// <param name="Start">The first day of the cycle.</param>
/// <param name="End">The last day of the cycle.</param>
/// <param name="NextStart">The first day of the cycle that follows.</param>
public sealed record BillingPeriod(DateOnly Start, DateOnly End, DateOnly NextStart);
