// <copyright file="SbcCommissionStatementDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.Sales.BoundedContext.Commissions;

/// <summary>
/// A agent commission statement, as the sales bounded context API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="TenantId">The tenant that owns the record.</param>
/// <param name="StatementNumber">The statement number.</param>
/// <param name="AgentName">The agent name.</param>
/// <param name="AgentJurisdiction">The agent jurisdiction.</param>
/// <param name="AccrualBasis">The accrual basis.</param>
/// <param name="PeriodLabel">The period label.</param>
/// <param name="Currency">The currency.</param>
/// <param name="CommissionableBase">The commissionable base.</param>
/// <param name="TierRules">The tier rules.</param>
/// <param name="SplitOverridePct">The split override percentage.</param>
/// <param name="GrossCommissionAmount">The gross commission amount.</param>
/// <param name="EnasarcoCompanyAmount">The enasarco company amount.</param>
/// <param name="EnasarcoAgentWithholding">The enasarco agent withholding.</param>
/// <param name="FirrAccrualAmount">The FIRR accrual amount.</param>
/// <param name="NetPayableAmount">The net payable amount.</param>
/// <param name="Status">The status.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record SbcCommissionStatementDto(
    Guid Id,
    Guid? TenantId,
    string StatementNumber,
    string AgentName,
    string AgentJurisdiction,
    string AccrualBasis,
    string PeriodLabel,
    string Currency,
    [property: FixedScaleDecimal(2)] decimal CommissionableBase,
    [property: JsonConverter(typeof(RawJsonStringConverter))] string? TierRules,
    [property: FixedScaleDecimal(2)] decimal SplitOverridePct,
    [property: FixedScaleDecimal(2)] decimal GrossCommissionAmount,
    [property: FixedScaleDecimal(2)] decimal EnasarcoCompanyAmount,
    [property: FixedScaleDecimal(2)] decimal EnasarcoAgentWithholding,
    [property: FixedScaleDecimal(2)] decimal FirrAccrualAmount,
    [property: FixedScaleDecimal(2)] decimal NetPayableAmount,
    string Status,
    DateTime? CreatedAt,
    DateTime? UpdatedAt);
