// <copyright file="IntercompanySettlement.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// What a paid amount means for a document.
/// </summary>
/// <param name="Applied">The amount applied to the mirror.</param>
/// <param name="State">Unpaid, partial or paid.</param>
/// <param name="Variance">The amount written as a variance when the document closes within the tolerance.</param>
public sealed record IntercompanySettlement(decimal Applied, string State, decimal Variance);
