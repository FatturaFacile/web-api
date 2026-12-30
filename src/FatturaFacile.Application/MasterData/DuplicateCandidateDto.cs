// <copyright file="DuplicateCandidateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>A candidate of the deduplication queue.</summary>
/// <param name="Id">The candidate.</param>
/// <param name="ExistingPartnerId">The duplicated partner.</param>
/// <param name="OtherPartnerId">The other partner.</param>
/// <param name="ExistingPartner">The duplicated partner summary.</param>
/// <param name="OtherPartner">The other partner summary.</param>
/// <param name="IncomingPartnerPayload">The key fields of the incoming record.</param>
/// <param name="SimilarityScorePercentage">The similarity.</param>
/// <param name="MatchReasons">Why it matches.</param>
/// <param name="Source">The origin.</param>
/// <param name="ResolutionAction">The decision.</param>
/// <param name="ResolvedByUserId">Who decided.</param>
/// <param name="ResolvedAt">When.</param>
/// <param name="CreatedAt">When found.</param>
public sealed record DuplicateCandidateDto(
    Guid Id,
    Guid ExistingPartnerId,
    Guid? OtherPartnerId,
    PartnerSummaryDto? ExistingPartner,
    PartnerSummaryDto? OtherPartner,
    IReadOnlyDictionary<string, string?> IncomingPartnerPayload,
    int SimilarityScorePercentage,
    IReadOnlyList<string> MatchReasons,
    string Source,
    string ResolutionAction,
    Guid? ResolvedByUserId,
    DateTime? ResolvedAt,
    DateTime? CreatedAt);
