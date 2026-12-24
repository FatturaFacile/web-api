// <copyright file="CompileTaxF24Command.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.TaxPayments;

/// <summary>Compiles the periodic F24 from the ERP (Laravel "CompilePeriodicF24FromErpModulesCommand").</summary>
public sealed record CompileTaxF24Command : ICommand<TaxF24CompilationDto>
{
    /// <summary>Gets the year.</summary>
    public int? Year { get; init; }

    /// <summary>Gets the period type, month or quarter.</summary>
    public string? PeriodType { get; init; }

    /// <summary>Gets the month or quarter.</summary>
    public int? Period { get; init; }

    /// <summary>Gets the ERP sources.</summary>
    public IReadOnlyList<string>? Sources { get; init; }

    /// <summary>Gets a value indicating whether available credits are offset.</summary>
    public bool ApplyCredits { get; init; }

    /// <summary>Gets the due date; defaults to the 16th of the month after the period.</summary>
    public DateOnly? PaymentDueDate { get; init; }

    /// <summary>Gets the model layout.</summary>
    public string? ModelType { get; init; }

    /// <summary>Gets the bank account that pays.</summary>
    public Guid? BankAccountId { get; init; }
}
