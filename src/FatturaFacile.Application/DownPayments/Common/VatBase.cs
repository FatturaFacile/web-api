// <copyright file="VatBase.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DownPayments.Common;

/// <summary>
/// The net of a source document at one VAT rate.
/// </summary>
/// <param name="Rate">The VAT rate in percent, with two decimals.</param>
/// <param name="Net">The net.</param>
public sealed record VatBase(decimal Rate, decimal Net);
