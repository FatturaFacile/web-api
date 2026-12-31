// <copyright file="DischargeSummaryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// The customs summary of a discharge.
/// </summary>
/// <param name="AuthorizationId">The authorization.</param>
/// <param name="AuthorizationCode">Its code.</param>
/// <param name="CustomsOfficeCode">The customs office.</param>
/// <param name="DischargeType">The discharge type.</param>
/// <param name="AllocationMethod">The allocation method.</param>
/// <param name="DischargeDate">The date.</param>
/// <param name="DischargeMrnNumber">The discharge MRN.</param>
/// <param name="Currency">The currency.</param>
/// <param name="TotalQuantity">Quantity.</param>
/// <param name="TotalNetWeightKg">Net weight.</param>
/// <param name="TotalCustomsValue">Customs value.</param>
/// <param name="TotalDutyDue">Duty due.</param>
/// <param name="TotalVatDue">VAT due.</param>
/// <param name="TotalDutyExtinguished">Duty extinguished.</param>
/// <param name="TotalVatExtinguished">VAT extinguished.</param>
/// <param name="TotalCguReleased">Guarantee released.</param>
/// <param name="CustomsDebtArises">Whether a customs debt arises.</param>
/// <param name="CustomsProspectusDocumentId">The documenting declaration.</param>
/// <param name="Lots">The number of parts.</param>
public sealed record DischargeSummaryDto(
    Guid AuthorizationId,
    string AuthorizationCode,
    string CustomsOfficeCode,
    string DischargeType,
    string AllocationMethod,
    DateOnly DischargeDate,
    string? DischargeMrnNumber,
    string Currency,
    decimal TotalQuantity,
    decimal TotalNetWeightKg,
    decimal TotalCustomsValue,
    decimal TotalDutyDue,
    decimal TotalVatDue,
    decimal TotalDutyExtinguished,
    decimal TotalVatExtinguished,
    decimal TotalCguReleased,
    bool CustomsDebtArises,
    Guid? CustomsProspectusDocumentId,
    int Lots);
