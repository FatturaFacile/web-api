// <copyright file="RmaStockOrigin.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// The document a stock movement of a return is booked for.
/// </summary>
/// <param name="Type">The type of the document.</param>
/// <param name="Id">The document.</param>
public readonly record struct RmaStockOrigin(string Type, Guid Id);
