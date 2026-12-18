// <copyright file="PayrollWageTypes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The wage types the transfer of the working time writes.</summary>
public static class PayrollWageTypes
{
    /// <summary>The hours of an hourly paid employee.</summary>
    public const string Hourly = "1001";

    /// <summary>The overtime, paid with 25 percent on top of the hourly rate.</summary>
    public const string Overtime125 = "1010";

    /// <summary>The 25 percent night supplement of occasional night workers.</summary>
    public const string Night125 = "1020";

    /// <summary>The 50 percent supplement of Sunday and public holiday work.</summary>
    public const string Sunday150 = "1030";
}
