// <copyright file="PayrollPaymentAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The bank account the salaries of some employees are paid from.</summary>
/// <param name="BankAccountId">The bank account.</param>
/// <param name="EmployeeIds">The employees paid from it; empty to take them by department or all that are left.</param>
/// <param name="DepartmentId">The department whose employees are paid from it.</param>
public sealed record PayrollPaymentAllocation(Guid? BankAccountId, IReadOnlyList<Guid?>? EmployeeIds, Guid? DepartmentId);
