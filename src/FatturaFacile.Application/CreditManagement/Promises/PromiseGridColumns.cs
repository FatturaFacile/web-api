// <copyright file="PromiseGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.CreditManagement;

namespace FatturaFacile.Application.CreditManagement.Promises;

/// <summary>The grid columns of the promises to pay.</summary>
public static class PromiseGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<CreditPromiseToPay> Map { get; } = new GridColumnMap<CreditPromiseToPay>()
        .Add("id", e => e.Id)
        .Add("case_id", e => e.CaseId)
        .Add("promised_on", e => e.PromisedOn)
        .Add("status", e => e.Status)
        .Add("resolved_on", e => e.ResolvedOn);
}
