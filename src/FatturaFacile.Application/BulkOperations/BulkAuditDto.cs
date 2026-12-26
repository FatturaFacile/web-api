// <copyright file="BulkAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BulkOperations;

/// <summary>The quality of the stored records of an entity.</summary>
/// <param name="Entity">The entity key.</param>
/// <param name="TotalRecords">The number of records.</param>
/// <param name="ScannedRecords">The number of records checked.</param>
/// <param name="Score">The share of clean records, 0 to 100.</param>
/// <param name="Issues">The problems, most frequent first.</param>
/// <param name="DuplicateGroups">The duplicates by key.</param>
public sealed record BulkAuditDto(
    string Entity,
    int TotalRecords,
    int ScannedRecords,
    decimal Score,
    IReadOnlyList<BulkAuditIssueDto> Issues,
    IReadOnlyList<BulkDuplicateKeyCountDto> DuplicateGroups);
