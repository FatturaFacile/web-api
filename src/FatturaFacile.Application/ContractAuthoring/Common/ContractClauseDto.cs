// <copyright file="ContractClauseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractAuthoring.Common;

/// <summary>
/// A clause of the library as the API returns it (Laravel "ClauseResource"): the list has no versions and no fallbacks, the
/// detail has both.
/// </summary>
/// <param name="Id">The clause.</param>
/// <param name="Code">The code.</param>
/// <param name="Title">The title.</param>
/// <param name="Category">The category.</param>
/// <param name="Status">The state: draft, approved or retired.</param>
/// <param name="CurrentVersionNo">The number of the latest version.</param>
/// <param name="CurrentBody">The text of the latest version, when the versions are loaded.</param>
/// <param name="Versions">Every version, when loaded.</param>
/// <param name="Fallbacks">Every fallback in rank order, when loaded.</param>
/// <param name="CreatedAt">When the clause was created.</param>
/// <param name="UpdatedAt">When the clause was last changed.</param>
public sealed record ContractClauseDto(
    Guid Id,
    string Code,
    string Title,
    string? Category,
    string Status,
    int CurrentVersionNo,
    string? CurrentBody,
    IReadOnlyList<ContractClauseVersionDto>? Versions,
    IReadOnlyList<ContractClauseFallbackDto>? Fallbacks,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
