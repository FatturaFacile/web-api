// <copyright file="HealthExpenseListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.HealthExpenses;

namespace FatturaFacile.Application.HealthExpenses;

/// <summary>The grid columns of the health expenses. The protected fiscal code is deliberately not a column.</summary>
public static class HealthExpenseListings
{
    /// <summary>Gets the columns.</summary>
    public static GridColumnMap<HealthExpense> Expenses { get; } = new GridColumnMap<HealthExpense>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("document_number", x => x.DocumentNumber)
        .Add("issue_date", x => x.IssueDate)
        .Add("payment_date", x => x.PaymentDate)
        .Add("expense_type", x => x.ExpenseType)
        .Add("amount", x => x.Amount)
        .Add("tax_rate", x => x.TaxRate)
        .Add("vat_nature", x => x.VatNature)
        .Add("payment_traceable", x => x.PaymentTraceable)
        .Add("patient_opposition", x => x.PatientOpposition)
        .Add("transmission_status", x => x.PatientOpposition ? HealthExpenseTransmissionStatuses.Opposed : HealthExpenseTransmissionStatuses.Pending)
        .Add("created_at", x => x.CreatedAt);
}
