// <copyright file="CommissionSettingsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Commissions;

/// <summary>
/// The accounts of the commission accrual, as the invoicing API returns them.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="ExpenseAccountId">The expense account.</param>
/// <param name="PayableAccountId">The payable account.</param>
/// <param name="CreatedAt">The creation time.</param>
/// <param name="UpdatedAt">The time of the last change.</param>
public sealed record CommissionSettingsDto(Guid Id, Guid? ExpenseAccountId, Guid? PayableAccountId, DateTime? CreatedAt, DateTime? UpdatedAt);
