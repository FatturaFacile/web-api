// <copyright file="ProfileChangeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.SupplierPortals;

/// <summary>A requested change of the company data.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="SupplierId">The supplier.</param>
/// <param name="Status">The status.</param>
/// <param name="CurrentValues">The values at the time of the request, by field.</param>
/// <param name="RequestedValues">The requested values, by field.</param>
/// <param name="Reason">Why the supplier asks.</param>
/// <param name="DecidedAt">When it was decided.</param>
/// <param name="DecisionNote">The note of the buyer.</param>
/// <param name="CreatedAt">When it was requested.</param>
public sealed record ProfileChangeDto(
    Guid Id,
    Guid SupplierId,
    string Status,
    IReadOnlyDictionary<string, string?> CurrentValues,
    IReadOnlyDictionary<string, string?> RequestedValues,
    string? Reason,
    DateTime? DecidedAt,
    string? DecisionNote,
    DateTime? CreatedAt);
