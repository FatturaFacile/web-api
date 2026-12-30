// <copyright file="TaxSectionSubtotal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxPayments;

/// <summary>The totals of a section.</summary>
/// <param name="Debit">The debit.</param>
/// <param name="Credit">The credit.</param>
public sealed record TaxSectionSubtotal(decimal Debit, decimal Credit);
