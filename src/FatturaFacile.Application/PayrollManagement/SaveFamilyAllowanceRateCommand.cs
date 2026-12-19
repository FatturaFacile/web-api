// <copyright file="SaveFamilyAllowanceRateCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Creates the family allowance rate of a canton, or changes the rate of the company that has the identifier.</summary>
public sealed record SaveFamilyAllowanceRateCommand : ICommand<PayrollFamilyAllowanceRateDto>, ITransactionalRequest
{
    /// <summary>The lowest monthly child allowance the federal law allows.</summary>
    public const decimal MinimumChildAllowance = 215m;

    /// <summary>The lowest monthly education allowance the federal law allows.</summary>
    public const decimal MinimumEducationAllowance = 268m;

    /// <summary>Gets the rate to change, none to create one.</summary>
    public Guid? Id { get; init; }

    /// <summary>Gets the canton code.</summary>
    public Optional<string?> Canton { get; init; }

    /// <summary>Gets the first day of validity.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the monthly child allowance.</summary>
    public Optional<decimal?> ChildAllowance { get; init; }

    /// <summary>Gets the monthly education allowance.</summary>
    public Optional<decimal?> EducationAllowance { get; init; }
}
