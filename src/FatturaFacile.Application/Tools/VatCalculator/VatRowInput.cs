// <copyright file="VatRowInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.VatCalculator;

/// <summary>One amount of a VAT calculation.</summary>
/// <param name="Amount">The net or gross amount, depending on the mode.</param>
/// <param name="Rate">The VAT rate in percent.</param>
public sealed record VatRowInput(decimal? Amount, decimal? Rate);
