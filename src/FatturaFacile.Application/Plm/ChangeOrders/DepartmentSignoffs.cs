// <copyright file="DepartmentSignoffs.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Plm;

namespace FatturaFacile.Application.Plm.ChangeOrders;

/// <summary>Says whether every department has approved.</summary>
public static class DepartmentSignoffs
{
    /// <summary>Checks the rows of an order.</summary>
    /// <param name="rows">The steps and sign-offs.</param>
    /// <returns>True when the four departments approved.</returns>
    public static bool Complete(IReadOnlyCollection<ChangeApproval> rows) =>
        PlmVocabulary.ApprovalDepartments.All(department => rows.Any(a =>
            string.Equals(a.Department, department, StringComparison.Ordinal)
            && string.Equals(a.Status, ChangeOrderVocabulary.StepApproved, StringComparison.Ordinal)));
}
