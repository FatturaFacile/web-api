// <copyright file="ReopenPayrollMonthCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reopens an approved or closed payroll run so that it can be calculated again; the reason is kept on the trail.</summary>
public sealed record ReopenPayrollMonthCommand : ICommand<PayrollRunDto>, ITransactionalRequest
{
    /// <summary>The shortest reason.</summary>
    public const int MinimumReasonLength = 5;

    /// <summary>The longest reason.</summary>
    public const int MaximumReasonLength = 1000;

    /// <summary>Gets the run.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the reason.</summary>
    public Optional<string?> Reason { get; init; }
}
