// <copyright file="EffectAllocationInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BillsPortfolio.Effects;

/// <summary>A schedule item an effect settles.</summary>
/// <param name="InvoiceInstallmentId">The customer invoice installment.</param>
/// <param name="ApOpenItemId">The supplier open item.</param>
/// <param name="Amount">The amount.</param>
public sealed record EffectAllocationInput(Guid? InvoiceInstallmentId, Guid? ApOpenItemId, decimal? Amount);
