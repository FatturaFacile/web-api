// <copyright file="CreatePayrollPaymentBatchesCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates the draft payment batches of the salaries of a closed payroll run, one for every bank account of the allocations.</summary>
public sealed record CreatePayrollPaymentBatchesCommand : ICommand<IReadOnlyList<PayrollPaymentBatchDto>>, ITransactionalRequest
{
    /// <summary>The most allocations of a request.</summary>
    public const int MaximumAllocations = 50;

    /// <summary>Gets the run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the allocations; the first that matches an employee pays the employee.</summary>
    public IReadOnlyList<PayrollPaymentAllocation>? Allocations { get; init; }
}
