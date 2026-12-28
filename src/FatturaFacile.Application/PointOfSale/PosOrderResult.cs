// <copyright file="PosOrderResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>The outcome of a checkout.</summary>
/// <param name="Order">The stored order.</param>
/// <param name="Created">False when the client key was already checked out.</param>
public sealed record PosOrderResult(PosOrderDto Order, bool Created);
