// <copyright file="CreditLineGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CollectionRemittances;

namespace FatturaFacile.Application.CollectionRemittances.CreditLines;

/// <summary>The grid columns of the credit lines.</summary>
public static class CreditLineGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<BankCreditLine> Map { get; } = new GridColumnMap<BankCreditLine>()
        .Add("id", e => e.Id)
        .Add("company_bank_account_id", e => e.CompanyBankAccountId)
        .Add("facility_type", e => e.FacilityType)
        .Add("granted_limit_amount", e => e.GrantedLimitAmount)
        .Add("utilized_amount", e => e.UtilizedAmount)
        .Add("available_amount", e => e.AvailableAmount)
        .Add("currency", e => e.Currency)
        .Add("valid_to", e => e.ValidTo)
        .Add("is_active", e => e.IsActive);
}
