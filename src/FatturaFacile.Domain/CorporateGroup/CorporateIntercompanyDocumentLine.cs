// <copyright file="CorporateIntercompanyDocumentLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.CorporateGroup;

/// <summary>A line of an intercompany document.</summary>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
public sealed record CorporateIntercompanyDocumentLine(string Description, decimal Quantity, decimal UnitPrice);
