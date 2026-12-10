// <copyright file="QuoteTaxBreakdown.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// The net and the tax of a quote at one VAT rate.
/// </summary>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Net">The net amount at the rate.</param>
/// <param name="Tax">The tax at the rate.</param>
public sealed record QuoteTaxBreakdown(decimal Rate, decimal Net, decimal Tax);
