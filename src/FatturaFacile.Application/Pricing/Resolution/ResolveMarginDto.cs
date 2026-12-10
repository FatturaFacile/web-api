// <copyright file="ResolveMarginDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// The margin verdict of a resolved cart.
/// </summary>
/// <param name="Status">The worst verdict of the lines.</param>
/// <param name="MarginPercent">The lowest margin among the lines with that verdict.</param>
/// <param name="ThresholdPercent">The minimum margin of that line's policy.</param>
/// <param name="DocumentMarginPercent">The margin of the whole cart, or <see langword="null"/> when its total is not positive.</param>
public sealed record ResolveMarginDto(string Status, string? MarginPercent, string? ThresholdPercent, string? DocumentMarginPercent);
