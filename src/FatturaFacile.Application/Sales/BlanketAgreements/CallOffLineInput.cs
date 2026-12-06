// <copyright file="CallOffLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.BlanketAgreements;

/// <summary>
/// A line of a call-off request body, before validation.
/// </summary>
/// <param name="BlanketAgreementLineId">The agreement line to release (required, must belong to the tenant).</param>
/// <param name="Quantity">The quantity to call off (greater than zero; required without an amount).</param>
/// <param name="Amount">The amount to call off, converted to a quantity at the net price of the line (greater than zero).</param>
public sealed record CallOffLineInput(Guid? BlanketAgreementLineId, decimal? Quantity, decimal? Amount);
