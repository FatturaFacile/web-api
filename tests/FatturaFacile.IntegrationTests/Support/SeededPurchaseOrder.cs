// <copyright file="SeededPurchaseOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// A purchase order written straight into the database, with the identifiers of its lines.
/// </summary>
/// <param name="Id">The order identifier.</param>
/// <param name="ItemIds">The line identifiers, in order.</param>
public sealed record SeededPurchaseOrder(Guid Id, IReadOnlyList<Guid> ItemIds);
