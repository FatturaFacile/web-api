// <copyright file="BomRevisionDiffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>The structural difference between two revisions.</summary>
/// <param name="FromBomId">The first revision.</param>
/// <param name="ToBomId">The second revision.</param>
/// <param name="FromRevision">The first label.</param>
/// <param name="ToRevision">The second label.</param>
/// <param name="Added">The added components.</param>
/// <param name="Removed">The removed components.</param>
/// <param name="Modified">The modified components.</param>
/// <param name="Summary">The counts.</param>
public sealed record BomRevisionDiffDto(
    Guid FromBomId,
    Guid ToBomId,
    string FromRevision,
    string ToRevision,
    IReadOnlyList<BomDiffLineDto> Added,
    IReadOnlyList<BomDiffLineDto> Removed,
    IReadOnlyList<BomDiffChangeDto> Modified,
    BomDiffSummaryDto Summary);
