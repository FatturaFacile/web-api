// <copyright file="ItalianPayrollAccountingImport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The accounting figures of the consultant for a month, and the journal entry they were posted in.</summary>
public sealed class ItalianPayrollAccountingImport : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the period.</summary>
    public Guid PayrollPeriodId { get; set; }

    /// <summary>Gets or sets the gross wages.</summary>
    public decimal TotalGrossWages { get; set; }

    /// <summary>Gets or sets the INPS contribution withheld from the employees.</summary>
    public decimal InpsEmployeeWithholding { get; set; }

    /// <summary>Gets or sets the INPS contribution of the employer.</summary>
    public decimal InpsEmployerContribution { get; set; }

    /// <summary>Gets or sets the IRPEF withheld.</summary>
    public decimal IrpefWithholding { get; set; }

    /// <summary>Gets or sets the regional and municipal surtaxes withheld.</summary>
    public decimal RegionalMunicipalAddizionali { get; set; }

    /// <summary>Gets or sets the TFR accrued in the month.</summary>
    public decimal TfrMonthlyAccrual { get; set; }

    /// <summary>Gets or sets the part of the TFR paid to the treasury fund or a pension fund.</summary>
    public decimal TfrFondoTesoreriaOrPrevidenza { get; set; }

    /// <summary>Gets or sets the INAIL accrual.</summary>
    public decimal InailAccrual { get; set; }

    /// <summary>Gets or sets the net salaries payable.</summary>
    public decimal NetPayable { get; set; }

    /// <summary>Gets or sets the journal entry the figures were posted in.</summary>
    public Guid? GlJournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
