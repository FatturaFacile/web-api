// <copyright file="RebateContributionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Rebates.Common;

/// <summary>
/// A marketing, co-marketing or listing contribution of a supplier agreement (Laravel "ContributionResource").
/// </summary>
/// <param name="Id">The contribution.</param>
/// <param name="AgreementId">The agreement.</param>
/// <param name="Kind">The kind.</param>
/// <param name="Description">The description.</param>
/// <param name="Amount">The amount.</param>
/// <param name="DueOn">The due date.</param>
/// <param name="Status">The status.</param>
/// <param name="AccrualId">The accrual that booked the contribution.</param>
public sealed record RebateContributionDto(Guid Id, Guid AgreementId, string Kind, string Description, decimal Amount, DateOnly DueOn, string Status, Guid? AccrualId);
