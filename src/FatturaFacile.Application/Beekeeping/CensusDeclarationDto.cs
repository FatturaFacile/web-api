// <copyright file="CensusDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Beekeeping;

/// <summary>
/// A census declaration.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="CensusYear">The census year.</param>
/// <param name="Country">The country.</param>
/// <param name="Status">"draft" or "submitted".</param>
/// <param name="WindowStart">The first day of the census window.</param>
/// <param name="WindowEnd">The last day of the census window.</param>
/// <param name="TotalHives">The productive hives.</param>
/// <param name="TotalNuclei">The nuclei.</param>
/// <param name="Snapshot">The figures per apiary.</param>
/// <param name="GeneratedAt">The generation time (UTC).</param>
/// <param name="SubmittedAt">The submission time (UTC).</param>
/// <param name="SubmissionReference">The submission reference.</param>
/// <param name="InWindow">Whether today lies in the census window.</param>
public sealed record CensusDeclarationDto(
    Guid Id,
    int CensusYear,
    string Country,
    string Status,
    DateOnly WindowStart,
    DateOnly WindowEnd,
    int TotalHives,
    int TotalNuclei,
    IReadOnlyList<CensusApiaryDto> Snapshot,
    DateTime GeneratedAt,
    DateTime? SubmittedAt,
    string? SubmissionReference,
    bool InWindow);
