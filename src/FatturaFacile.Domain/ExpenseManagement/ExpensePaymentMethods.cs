// <copyright file="ExpensePaymentMethods.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ExpenseManagement;

/// <summary>How an expense was paid.</summary>
public static class ExpensePaymentMethods
{
    /// <summary>The employee paid and is reimbursed.</summary>
    public const string EmployeeOutOfPocket = "employee_out_of_pocket";

    /// <summary>Paid with a corporate card.</summary>
    public const string CorporateCard = "corporate_card";

    /// <summary>Gets every accepted value.</summary>
    public static IReadOnlyList<string> All { get; } = [EmployeeOutOfPocket, CorporateCard];
}
