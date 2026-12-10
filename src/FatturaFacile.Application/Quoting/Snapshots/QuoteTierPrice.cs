// <copyright file="QuoteTierPrice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// A volume price of a quote line: from the minimum quantity, the unit price applies.
/// </summary>
/// <param name="MinQty">The minimum quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record QuoteTierPrice(decimal MinQty, decimal UnitPrice);
