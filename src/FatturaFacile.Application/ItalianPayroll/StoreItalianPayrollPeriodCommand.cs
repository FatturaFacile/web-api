// <copyright file="StoreItalianPayrollPeriodCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Opens the payroll of a month; when the month is already open the existing period is returned.</summary>
public sealed record StoreItalianPayrollPeriodCommand : ICommand<ItalianPayrollPeriodSaved>, ITransactionalRequest
{
    /// <summary>Gets the legal entity (null for the whole company).</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int? Month { get; init; }

    /// <summary>Gets a value indicating whether the thirteenth month salary is paid in the month.</summary>
    public bool? IncludeTredicesima { get; init; }

    /// <summary>Gets a value indicating whether the fourteenth month salary is paid in the month.</summary>
    public bool? IncludeQuattordicesima { get; init; }
}
