// <copyright file="ClmVersionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A version snapshot of a contract as the API returns it (Laravel "ClmVersionResource").
/// </summary>
/// <param name="Id">The version.</param>
/// <param name="ContractId">The contract.</param>
/// <param name="VersionNumber">The number of the version.</param>
/// <param name="ChangeSummary">What changed.</param>
/// <param name="DiffPayload">The changes.</param>
/// <param name="SnapshotPayload">The snapshot.</param>
/// <param name="DocumentFileId">The document file.</param>
/// <param name="ContentHash">The SHA-256 of the snapshot.</param>
/// <param name="CreatedBy">Who created the version.</param>
/// <param name="CreatedAt">When the version was created.</param>
public sealed record ClmVersionDto(
    Guid Id,
    Guid ContractId,
    int VersionNumber,
    string ChangeSummary,
    JsonElement? DiffPayload,
    JsonElement? SnapshotPayload,
    Guid? DocumentFileId,
    string ContentHash,
    Guid? CreatedBy,
    DateTime? CreatedAt);
