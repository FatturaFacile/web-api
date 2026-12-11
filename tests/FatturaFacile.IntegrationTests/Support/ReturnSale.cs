// <copyright file="ReturnSale.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// An invoice sold and its only line.
/// </summary>
/// <param name="Invoice">The invoice.</param>
/// <param name="Item">The line.</param>
public sealed record ReturnSale(string Invoice, string Item);
