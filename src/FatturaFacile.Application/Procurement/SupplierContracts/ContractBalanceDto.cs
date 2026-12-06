// <copyright file="ContractBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;

namespace FatturaFacile.Application.Procurement.SupplierContracts;

/// <summary>
/// The live balance of a framework agreement (Laravel "BlanketAgreementBalanceService::balance"): the ceiling and the
/// guaranteed minimum spend against what the call-off orders committed, received and invoiced. Amounts and percentages are
/// two-decimal texts.
/// </summary>
/// <param name="ContractId">The agreement.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status of the agreement.</param>
/// <param name="CeilingAmount">The ceiling (zero means none).</param>
/// <param name="MinimumSpendAmount">The guaranteed minimum spend.</param>
/// <param name="OrderedAmount">The amount ordered, net of cancelled quantities.</param>
/// <param name="ReceivedAmount">The amount received, net of returns.</param>
/// <param name="InvoicedAmount">The amount invoiced.</param>
/// <param name="RemainingCeiling">The ceiling not yet ordered, or <see langword="null"/> without a ceiling.</param>
/// <param name="CeilingUsedPercent">The percentage of the ceiling ordered, or <see langword="null"/> without a ceiling.</param>
/// <param name="MinimumShortfall">The minimum spend still to be ordered, or <see langword="null"/> without a minimum.</param>
/// <param name="MinimumReachedPercent">The percentage of the minimum ordered, or <see langword="null"/> without a minimum.</param>
/// <param name="AlertThresholdPercent">The percentage of the ceiling from which the balance warns.</param>
/// <param name="Lines">The balance of every agreement line.</param>
/// <param name="Alerts">The alerts raised.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "A flat response contract that mirrors the Laravel balance field by field.")]
public sealed record ContractBalanceDto(
    Guid ContractId,
    string Currency,
    string Status,
    string CeilingAmount,
    string? MinimumSpendAmount,
    string OrderedAmount,
    string ReceivedAmount,
    string InvoicedAmount,
    string? RemainingCeiling,
    string? CeilingUsedPercent,
    string? MinimumShortfall,
    string? MinimumReachedPercent,
    string AlertThresholdPercent,
    IReadOnlyList<ContractBalanceLineDto> Lines,
    IReadOnlyList<ContractBalanceAlertDto> Alerts);
