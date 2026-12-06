// <copyright file="MatchScenario.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// The documents seeded for a matching test: an order with one line, its receipt and a supplier invoice of the same supplier.
/// </summary>
/// <param name="Supplier">The supplier.</param>
/// <param name="Order">The purchase order.</param>
/// <param name="OrderLine">The line of the order.</param>
/// <param name="Receipt">The goods receipt.</param>
/// <param name="Invoice">The supplier invoice.</param>
public sealed record MatchScenario(Guid Supplier, Guid Order, Guid OrderLine, Guid Receipt, Guid Invoice);
