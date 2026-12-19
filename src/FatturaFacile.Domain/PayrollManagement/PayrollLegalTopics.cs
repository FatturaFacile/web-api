// <copyright file="PayrollLegalTopics.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.PayrollManagement;

/// <summary>The topics the legal parameters of the payroll are kept for.</summary>
public static class PayrollLegalTopics
{
    /// <summary>Old age and survivors insurance, disability insurance and income compensation.</summary>
    public const string Ahv = "ahv";

    /// <summary>Unemployment insurance.</summary>
    public const string Alv = "alv";

    /// <summary>Occupational pension (second pillar).</summary>
    public const string Bvg = "bvg";

    /// <summary>Accident insurance.</summary>
    public const string Uvg = "uvg";

    /// <summary>Daily sickness allowance insurance.</summary>
    public const string Ktg = "ktg";

    /// <summary>Family allowances.</summary>
    public const string FamilyAllowance = "family_allowance";

    /// <summary>Withholding tax at source.</summary>
    public const string WithholdingTax = "withholding_tax";

    /// <summary>The exchange rate between the franc and the euro.</summary>
    public const string ExchangeRate = "exchange_rate";

    /// <summary>Gets every topic.</summary>
    public static IReadOnlyList<string> All { get; } = [Ahv, Alv, Bvg, Uvg, Ktg, FamilyAllowance, WithholdingTax, ExchangeRate];
}
