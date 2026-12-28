// <copyright file="PosVatRuleRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A VAT code cached by the tills.</summary>
/// <param name="Id">The code identifier.</param>
/// <param name="Code">The code.</param>
/// <param name="Description">The description.</param>
/// <param name="Rate">The rate in percent.</param>
/// <param name="Nature">The Italian exemption nature.</param>
public sealed record PosVatRuleRow(Guid Id, string Code, string? Description, decimal Rate, string? Nature);
