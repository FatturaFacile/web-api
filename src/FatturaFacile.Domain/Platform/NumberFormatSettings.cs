// <copyright file="NumberFormatSettings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Platform;

/// <summary>The number separators a company overrides.</summary>
/// <param name="DecimalSeparator">The decimal separator.</param>
/// <param name="ThousandsSeparator">The thousands separator, possibly empty.</param>
public sealed record NumberFormatSettings(string DecimalSeparator, string ThousandsSeparator);
