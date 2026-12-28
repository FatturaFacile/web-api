// <copyright file="MergeAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.MasterData;

/// <summary>One partner absorbed by another.</summary>
/// <param name="Id">The record.</param>
/// <param name="SurvivorPartnerId">The kept partner.</param>
/// <param name="AbsorbedPartnerId">The archived partner.</param>
/// <param name="SurvivorPartner">The kept partner summary.</param>
/// <param name="AbsorbedPartner">The archived partner summary.</param>
/// <param name="AbsorbedPartnerSnapshot">The archived fields.</param>
/// <param name="FieldResolutionMap">The outcome per field.</param>
/// <param name="ReassignedInvoicesCount">Invoices moved.</param>
/// <param name="ReassignedOrdersCount">Orders moved.</param>
/// <param name="ReassignedLedgerEntriesCount">Ledger entries moved.</param>
/// <param name="ReassignedRelationsSummary">Rows per table column.</param>
/// <param name="ExecutedByUserId">Who merged.</param>
/// <param name="CreatedAt">When.</param>
public sealed record MergeAuditDto(
    Guid Id,
    Guid SurvivorPartnerId,
    Guid AbsorbedPartnerId,
    PartnerSummaryDto? SurvivorPartner,
    PartnerSummaryDto? AbsorbedPartner,
    IReadOnlyDictionary<string, string?> AbsorbedPartnerSnapshot,
    IReadOnlyDictionary<string, FieldResolutionDto> FieldResolutionMap,
    int ReassignedInvoicesCount,
    int ReassignedOrdersCount,
    int ReassignedLedgerEntriesCount,
    RelationsSummaryDto ReassignedRelationsSummary,
    Guid? ExecutedByUserId,
    DateTime? CreatedAt);
