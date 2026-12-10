// <copyright file="AuditLastCheckpointDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AuditLedger.Integrity;

/// <summary>
/// The latest checkpoint, as the integrity status shows it.
/// </summary>
/// <param name="Id">The id.</param>
/// <param name="Type">The type.</param>
/// <param name="Sequence">The sequence.</param>
/// <param name="Hash">The hash.</param>
/// <param name="CreatedAt">When it was created (ISO 8601).</param>
/// <param name="AnchoredAt">When it was anchored (ISO 8601).</param>
/// <param name="AnchorUri">Where it was anchored.</param>
public sealed record AuditLastCheckpointDto(Guid Id, string Type, long Sequence, string Hash, string CreatedAt, string? AnchoredAt, string? AnchorUri);
