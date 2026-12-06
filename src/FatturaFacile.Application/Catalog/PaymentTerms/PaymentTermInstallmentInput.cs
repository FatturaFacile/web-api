// <copyright file="PaymentTermInstallmentInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Catalog.PaymentTerms;

/// <summary>
/// An installment of a save request ("installments.*"): both values are required.
/// </summary>
/// <param name="Percent">The share of the amount (greater than 0, at most 100).</param>
/// <param name="Days">The days after the base date (0 to 365).</param>
public sealed record PaymentTermInstallmentInput(decimal? Percent, int? Days);
