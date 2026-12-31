// <copyright file="AssociationFeeQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Associations.Common;

/// <summary>What a plan costs a member for a period.</summary>
/// <param name="Gross">The amount before the family discount.</param>
/// <param name="Discount">The family discount.</param>
/// <param name="Net">The amount due.</param>
public sealed record AssociationFeeQuote(decimal Gross, decimal Discount, decimal Net);
