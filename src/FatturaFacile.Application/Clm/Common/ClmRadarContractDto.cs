// <copyright file="ClmRadarContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Clm.Common;

/// <summary>
/// A contract on the cancellation notice radar.
/// </summary>
/// <param name="Id">The contract.</param>
/// <param name="ContractNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="CounterpartyType">The kind of counterparty.</param>
/// <param name="CounterpartyName">The counterparty name.</param>
/// <param name="Category">The category.</param>
/// <param name="RenewalType">The renewal type.</param>
/// <param name="LastValidCancellationDate">The last day a termination notice is valid.</param>
/// <param name="DaysRemaining">The days left to the deadline.</param>
/// <param name="TotalContractValue">The total value, as a decimal string with four decimals.</param>
/// <param name="Currency">The currency.</param>
public sealed record ClmRadarContractDto(
    Guid Id,
    string ContractNumber,
    string Title,
    string CounterpartyType,
    string? CounterpartyName,
    string Category,
    string RenewalType,
    DateOnly? LastValidCancellationDate,
    int? DaysRemaining,
    string TotalContractValue,
    string Currency);
