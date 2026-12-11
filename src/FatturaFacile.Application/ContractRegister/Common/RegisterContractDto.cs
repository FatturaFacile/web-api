// <copyright file="RegisterContractDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ContractRegister.Common;

/// <summary>
/// A contract of the register as the API returns it (Laravel "ContractResource").
/// </summary>
/// <param name="Kind">The kind of contract: customer or supplier.</param>
/// <param name="Id">The contract.</param>
/// <param name="ContractNumber">The number.</param>
/// <param name="Title">The title.</param>
/// <param name="CounterpartyId">The supplier (or customer) on the other side.</param>
/// <param name="StartDate">The first day.</param>
/// <param name="EndDate">The last day.</param>
/// <param name="ContractValue">The committed value.</param>
/// <param name="Currency">The currency; none for a supplier contract, which has no own currency in the register.</param>
/// <param name="Status">The status as stored.</param>
/// <param name="AutoRenew">Whether the contract renews itself.</param>
/// <param name="NoticePeriodDays">The notice period in days.</param>
/// <param name="RenewalTermMonths">The renewal term in months.</param>
/// <param name="AlertDaysBefore">The days before the end that raise an alert.</param>
/// <param name="NoticeDeadline">The last day to give notice.</param>
/// <param name="NoticeGivenAt">When notice was given.</param>
/// <param name="LifecycleStatus">The status on the lifecycle; none when the stored status is outside it.</param>
/// <param name="AllowedTransitions">The statuses the contract can move to.</param>
/// <param name="DaysToNoticeDeadline">The days left to give notice; none when the contract is not in force or has no deadline.</param>
/// <param name="NoticeGivenLate">Whether notice was given after the deadline.</param>
public sealed record RegisterContractDto(
    string Kind,
    Guid Id,
    string ContractNumber,
    string Title,
    Guid CounterpartyId,
    DateOnly StartDate,
    DateOnly EndDate,
    decimal ContractValue,
    string? Currency,
    string Status,
    bool AutoRenew,
    int? NoticePeriodDays,
    int? RenewalTermMonths,
    int AlertDaysBefore,
    DateOnly? NoticeDeadline,
    DateTime? NoticeGivenAt,
    string? LifecycleStatus,
    IReadOnlyList<string> AllowedTransitions,
    int? DaysToNoticeDeadline,
    bool NoticeGivenLate);
