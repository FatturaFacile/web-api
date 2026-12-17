// <copyright file="AccountingSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Accounting;

/// <summary>The account codes in force for the manufacturing postings.</summary>
/// <param name="RawMaterialAccountCode">Raw materials.</param>
/// <param name="WipAccountCode">Work in progress.</param>
/// <param name="FinishedGoodsAccountCode">Finished goods.</param>
/// <param name="LaborAbsorbedAccountCode">Labor absorbed.</param>
/// <param name="OverheadAbsorbedAccountCode">Overhead absorbed.</param>
/// <param name="SubcontractAccrualAccountCode">Subcontracting accrual.</param>
/// <param name="MaterialVarianceAccountCode">Material variance.</param>
/// <param name="LaborVarianceAccountCode">Labor variance.</param>
/// <param name="OverheadVarianceAccountCode">Overhead variance.</param>
/// <param name="SubcontractVarianceAccountCode">Subcontracting variance.</param>
public sealed record AccountingSettingsDto(
    string RawMaterialAccountCode,
    string WipAccountCode,
    string FinishedGoodsAccountCode,
    string LaborAbsorbedAccountCode,
    string OverheadAbsorbedAccountCode,
    string SubcontractAccrualAccountCode,
    string MaterialVarianceAccountCode,
    string LaborVarianceAccountCode,
    string OverheadVarianceAccountCode,
    string SubcontractVarianceAccountCode);
