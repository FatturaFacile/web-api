// <copyright file="FatturaPaWithholding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Purchases.PassiveInvoices;

/// <summary>
/// A withholding tax block ("DatiRitenuta") of a received document.
/// </summary>
/// <param name="Type">The withholding type (RT01 and so on).</param>
/// <param name="Amount">The amount withheld.</param>
/// <param name="Rate">The withholding rate percentage.</param>
/// <param name="Reason">The payment reason code, or <see langword="null"/>.</param>
/// <param name="Taxable">The amount the tax is computed on.</param>
public sealed record FatturaPaWithholding(string Type, decimal Amount, decimal Rate, string? Reason, decimal Taxable);
