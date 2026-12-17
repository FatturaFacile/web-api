// <copyright file="CreateContractCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.Contracts;

/// <summary>Starts a new contract that supersedes the active one.</summary>
public sealed record CreateContractCommand : ContractNoticeFields, ICommand<EmploymentContractDto>, ITransactionalRequest
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the contract number.</summary>
    public Optional<string?> ContractNumber { get; init; }

    /// <summary>Gets the contract type.</summary>
    public Optional<string?> ContractType { get; init; }

    /// <summary>Gets the employment type.</summary>
    public Optional<string?> EmploymentType { get; init; }

    /// <summary>Gets the job grade.</summary>
    public Optional<Guid?> JobGradeId { get; init; }

    /// <summary>Gets the first day.</summary>
    public Optional<DateOnly?> StartDate { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the full-time equivalent percentage.</summary>
    public Optional<decimal?> FtePercentage { get; init; }

    /// <summary>Gets the gross annual salary.</summary>
    public Optional<decimal?> BaseAnnualSalary { get; init; }

    /// <summary>Gets the hourly rate.</summary>
    public Optional<decimal?> HourlyRate { get; init; }

    /// <summary>Gets the loaded hourly cost.</summary>
    public Optional<decimal?> LoadedHourlyCost { get; init; }

    /// <summary>Gets the currency.</summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>Gets the salary components.</summary>
    public IReadOnlyList<SalaryComponentFields> SalaryComponents { get; init; } = [];
}
