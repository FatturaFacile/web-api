// <copyright file="PosReportMovementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A drawer movement listed on a Z report.</summary>
/// <param name="Type">The type.</param>
/// <param name="Amount">The amount.</param>
/// <param name="Reason">The reason.</param>
/// <param name="Reference">The reference.</param>
/// <param name="OccurredAt">When.</param>
public sealed record PosReportMovementDto(string Type, decimal Amount, string? Reason, string? Reference, DateTime? OccurredAt);
