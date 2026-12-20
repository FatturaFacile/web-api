// <copyright file="ImportAccountingCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Records the accounting figures the consultant calculated for a month and posts them to the general ledger.</summary>
public sealed record ImportAccountingCommand : ICommand<AccountingImportDto>, ITransactionalRequest
{
    /// <summary>Gets the period.</summary>
    public Guid PeriodId { get; init; }

    /// <summary>Gets the gross wages.</summary>
    public decimal? TotalGrossWages { get; init; }

    /// <summary>Gets the INPS contribution withheld from the employees.</summary>
    public decimal? InpsEmployeeWithholding { get; init; }

    /// <summary>Gets the INPS contribution of the employer.</summary>
    public decimal? InpsEmployerContribution { get; init; }

    /// <summary>Gets the IRPEF withheld.</summary>
    public decimal? IrpefWithholding { get; init; }

    /// <summary>Gets the regional and municipal surtaxes withheld.</summary>
    public decimal? RegionalMunicipalAddizionali { get; init; }

    /// <summary>Gets the TFR accrued in the month.</summary>
    public decimal? TfrMonthlyAccrual { get; init; }

    /// <summary>Gets the part of the TFR paid to the treasury fund or a pension fund.</summary>
    public decimal? TfrFondoTesoreriaOrPrevidenza { get; init; }

    /// <summary>Gets the INAIL accrual (zero when absent).</summary>
    public decimal? InailAccrual { get; init; }

    /// <summary>Gets the net salaries payable.</summary>
    public decimal? NetPayable { get; init; }

    /// <summary>Gets the company the figures are about (the request accepts it, the figures belong to the active company).</summary>
    public Guid? CompanyId { get; init; }

    /// <summary>Gets the net salary of each employee.</summary>
    public IReadOnlyList<EmployeeNetInput>? EmployeeNets { get; init; }
}
