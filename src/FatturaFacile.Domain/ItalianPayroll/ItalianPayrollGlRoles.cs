// <copyright file="ItalianPayrollGlRoles.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>The roles of the general ledger accounts the monthly payroll entry is posted to.</summary>
public static class ItalianPayrollGlRoles
{
    /// <summary>The cost of the gross wages.</summary>
    public const string GrossWages = "gross_wages";

    /// <summary>The cost of the INPS contributions of the employer (and of the INAIL accrual).</summary>
    public const string EmployerInps = "employer_inps";

    /// <summary>The cost of the monthly TFR accrual.</summary>
    public const string TfrAccrual = "tfr_accrual";

    /// <summary>The net salaries payable to the employees.</summary>
    public const string NetPayable = "net_payable";

    /// <summary>The INPS (and INAIL) contributions payable.</summary>
    public const string InpsPayable = "inps_payable";

    /// <summary>The IRPEF withholding payable.</summary>
    public const string IrpefPayable = "irpef_payable";

    /// <summary>The regional and municipal surtaxes payable.</summary>
    public const string AddizionaliPayable = "addizionali_payable";

    /// <summary>The TFR provision fund.</summary>
    public const string TfrFund = "tfr_fund";

    /// <summary>Gets every role.</summary>
    public static IReadOnlyList<string> All { get; } =
        [GrossWages, EmployerInps, TfrAccrual, NetPayable, InpsPayable, IrpefPayable, AddizionaliPayable, TfrFund];
}
