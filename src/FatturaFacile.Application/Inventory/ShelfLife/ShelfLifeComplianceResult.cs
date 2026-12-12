// <copyright file="ShelfLifeComplianceResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.ShelfLife;

/// <summary>
/// Whether a lot meets a minimum residual shelf life.
/// </summary>
/// <param name="Compliant">Whether the lot meets the requirement.</param>
/// <param name="FailedOn">"days" or "percent" when it does not.</param>
public sealed record ShelfLifeComplianceResult(bool Compliant, string? FailedOn);
