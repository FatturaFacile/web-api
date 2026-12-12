// <copyright file="DiscountListGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.BillsPortfolio;

namespace FatturaFacile.Application.BillsPortfolio.Lists;

/// <summary>The grid columns of the lists.</summary>
public static class DiscountListGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<BillDiscountList> Map { get; } = new GridColumnMap<BillDiscountList>()
        .Add("id", e => e.Id)
        .Add("batch_number", e => e.BatchNumber)
        .Add("list_number", e => e.ListNumber)
        .Add("list_type", e => e.ListType)
        .Add("status", e => e.Status)
        .Add("presentation_date", e => e.PresentationDate)
        .Add("currency", e => e.Currency)
        .Add("total_nominal_amount", e => e.TotalNominalAmount)
        .Add("company_bank_account_id", e => e.BankAccountId)
        .Add("created_at", e => e.CreatedAt);
}
