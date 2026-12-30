// <copyright file="PayrollWageTypeRecord.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>A wage type of the payroll: the code of a payslip line with the insurances and taxes it is subject to.</summary>
public sealed class PayrollWageTypeRecord : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code (1 to 6 digits or capital letters).</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind (Earning, Allowance, Deduction and so on).</summary>
    public string Kind { get; set; } = "Earning";

    /// <summary>Gets or sets a value indicating whether the AHV, IV and EO contributions are due.</summary>
    public bool SubjectToAhv { get; set; }

    /// <summary>Gets or sets a value indicating whether the ALV contribution is due.</summary>
    public bool SubjectToAlv { get; set; }

    /// <summary>Gets or sets a value indicating whether the UVG premium is due.</summary>
    public bool SubjectToUvg { get; set; }

    /// <summary>Gets or sets a value indicating whether the daily sickness allowance premium is due.</summary>
    public bool SubjectToKtg { get; set; }

    /// <summary>Gets or sets a value indicating whether the pension fund contribution is due.</summary>
    public bool SubjectToBvg { get; set; }

    /// <summary>Gets or sets a value indicating whether the withholding tax is due.</summary>
    public bool SubjectToWithholdingTax { get; set; }

    /// <summary>Gets or sets a value indicating whether the wage type is an irregular payment.</summary>
    public bool IsIrregular { get; set; }

    /// <summary>Gets or sets the box of the salary certificate.</summary>
    public string? CertificateBox { get; set; }

    /// <summary>Gets or sets the position in the lists.</summary>
    public int SortOrder { get; set; }

    /// <summary>Gets or sets a value indicating whether the wage type is part of the standard catalog (it cannot be deleted or recoded).</summary>
    public bool IsSystem { get; set; }

    /// <summary>Gets or sets a value indicating whether the wage type can be used.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
