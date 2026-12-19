// <copyright file="PayrollAgreementFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The fields of the body that creates or changes a collective agreement; the values that are not sent stay as they are.</summary>
public abstract record PayrollAgreementFields
{
    /// <summary>Gets the code.</summary>
    public Optional<string?> Code { get; init; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the weekly hours.</summary>
    public Optional<decimal?> WeeklyHours { get; init; }

    /// <summary>Gets the number of installments.</summary>
    public Optional<int?> Installments { get; init; }

    /// <summary>Gets the month of the fourteenth installment.</summary>
    public Optional<int?> FourteenthMonth { get; init; }

    /// <summary>Gets the employer social security rate in percent.</summary>
    public Optional<decimal?> EmployerInpsRatePercent { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
