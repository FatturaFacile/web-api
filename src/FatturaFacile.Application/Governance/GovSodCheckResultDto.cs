// <copyright file="GovSodCheckResultDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Governance;

/// <summary>The outcome of testing an assignment.</summary>
/// <param name="Blocked">Whether a blocking conflict without exception exists.</param>
/// <param name="Conflicts">The conflicts.</param>
public sealed record GovSodCheckResultDto(bool Blocked, IReadOnlyList<GovSodConflictDto> Conflicts);
