// <copyright file="CaseGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Cases;

/// <summary>The grid columns of the collection cases.</summary>
public static class CaseGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditCollectionCase> Map { get; } = new GridColumnMap<CreditCollectionCase>()
        .Add("id", e => e.Id)
        .Add("case_number", e => e.CaseNumber)
        .Add("customer_id", e => e.CustomerId)
        .Add("status", e => e.Status)
        .Add("priority", e => e.Priority)
        .Add("collector_id", e => e.CollectorId)
        .Add("opened_on", e => e.OpenedOn)
        .Add("next_action_on", e => e.NextActionOn);
}
