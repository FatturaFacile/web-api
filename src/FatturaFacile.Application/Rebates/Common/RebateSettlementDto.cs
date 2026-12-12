// <copyright file="RebateSettlementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A rebate settlement (Laravel "SettlementResource").
/// </summary>
/// <param name="Id">The settlement.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Agreement">The agreement, in brief.</param>
/// <param name="Amount">The settled amount.</param>
/// <param name="Currency">The currency.</param>
/// <param name="SettlementType">The settlement type.</param>
/// <param name="CreditNoteId">The credit note issued to the customer.</param>
/// <param name="SettledOn">The settlement date.</param>
/// <param name="Notes">The notes.</param>
/// <param name="Status">The status.</param>
/// <param name="DocumentId">The document the settlement issued (the credit note).</param>
/// <param name="Accruals">The accruals the settlement settled, when requested.</param>
/// <param name="CreatedAt">When the settlement was created.</param>
public sealed record RebateSettlementDto(
    Guid Id,
    Guid AgreementId,
    RebateSettlementAgreementDto? Agreement,
    decimal Amount,
    string Currency,
    string SettlementType,
    Guid? CreditNoteId,
    DateOnly SettledOn,
    string? Notes,
    string Status,
    Guid? DocumentId,
    IReadOnlyList<RebateAccrualDto>? Accruals,
    DateTime? CreatedAt);
