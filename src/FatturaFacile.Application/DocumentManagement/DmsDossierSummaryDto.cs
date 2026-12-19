// <copyright file="DmsDossierSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>What the dossier of a record holds, as far as the caller may see.</summary>
/// <param name="Type">The type of the record.</param>
/// <param name="Id">The record.</param>
/// <param name="Label">What the record is called.</param>
/// <param name="DocumentCount">The number of documents.</param>
/// <param name="ConfidentialCount">How many of them are confidential.</param>
/// <param name="TotalSizeBytes">The size of the current files, in bytes.</param>
/// <param name="LastDocumentAt">When the latest document was filed.</param>
/// <param name="ByType">The documents counted by type.</param>
public sealed record DmsDossierSummaryDto(
    string Type,
    Guid Id,
    string Label,
    int DocumentCount,
    int ConfidentialCount,
    long TotalSizeBytes,
    DateTime? LastDocumentAt,
    IReadOnlyList<DmsDossierTypeCountDto> ByType);
