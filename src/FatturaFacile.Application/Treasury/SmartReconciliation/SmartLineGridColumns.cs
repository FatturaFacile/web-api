// <copyright file="SmartLineGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Banking;

namespace FatturaFacile.Application.Treasury.SmartReconciliation;

/// <summary>The grid columns of the workbench.</summary>
public static class SmartLineGridColumns
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<BankStatementLine> Map { get; } = new GridColumnMap<BankStatementLine>()
        .Add("id", l => l.Id)
        .Add("booking_date", l => l.BookingDate)
        .Add("line_number", l => l.LineNumber)
        .Add("direction", l => l.Direction)
        .Add("amount", l => l.Amount)
        .Add("currency", l => l.Currency)
        .Add("description", l => l.Description)
        .Add("counterpart_name", l => l.CounterpartName)
        .Add("reference", l => l.Reference)
        .Add("reconciled", l => l.Reconciled);
}
