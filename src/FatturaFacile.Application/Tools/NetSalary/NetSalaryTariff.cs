// <copyright file="NetSalaryTariff.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>The imported withholding tax tariff as far as a calculation needs it.</summary>
/// <param name="Rows">The rows of the candidate codes of the canton and year.</param>
/// <param name="Imported">Whether any tariff of the canton and year was imported.</param>
public sealed record NetSalaryTariff(IReadOnlyList<PayrollWithholdingTaxTariffRecord> Rows, bool Imported)
{
    /// <summary>Gets the answer of a situation that needs no tariff.</summary>
    public static NetSalaryTariff None { get; } = new([], Imported: false);
}
