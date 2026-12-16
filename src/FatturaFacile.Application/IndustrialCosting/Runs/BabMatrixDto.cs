// <copyright file="BabMatrixDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Runs;

/// <summary>The BAB sheet of a run.</summary>
/// <param name="Run">The run.</param>
/// <param name="Columns">The centers.</param>
/// <param name="Rows">The tiers.</param>
/// <param name="Transfers">The transfers.</param>
public sealed record BabMatrixDto(
    AllocationRunDto Run, IReadOnlyList<BabColumnDto> Columns, IReadOnlyList<BabRowDto> Rows, IReadOnlyList<AuditTransferDto> Transfers);
