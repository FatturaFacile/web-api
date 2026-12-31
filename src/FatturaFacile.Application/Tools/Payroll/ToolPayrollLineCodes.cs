// <copyright file="ToolPayrollLineCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Tools.Payroll;

/// <summary>The lines of the payroll tools; the web application translates them.</summary>
public static class ToolPayrollLineCodes
{
    /// <summary>AHV, IV and EO.</summary>
    public const string Ahv = "ahv";

    /// <summary>Unemployment insurance.</summary>
    public const string Alv = "alv";

    /// <summary>Non-occupational accident insurance.</summary>
    public const string Nbu = "nbu";

    /// <summary>Pension fund.</summary>
    public const string Bvg = "bvg";

    /// <summary>Family allowance fund contribution of the employee (Valais).</summary>
    public const string EmployeeFamilyFund = "family_fund";

    /// <summary>Withholding tax.</summary>
    public const string SourceTax = "source";

    /// <summary>Occupational accident insurance.</summary>
    public const string Bu = "bu";

    /// <summary>Daily sickness allowance insurance.</summary>
    public const string Ktg = "ktg";

    /// <summary>Family allowance fund of the employer.</summary>
    public const string Fak = "fak";

    /// <summary>Other cantonal funds charged to the employer.</summary>
    public const string OtherFunds = "other";

    /// <summary>Administration fee of the compensation office.</summary>
    public const string Administration = "admin";
}
