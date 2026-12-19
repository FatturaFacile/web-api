// <copyright file="FrontierWithholdingAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>What a set of payslips adds up to for the tax authorities, in Swiss francs.</summary>
/// <param name="Gross">The gross salary.</param>
/// <param name="Basis">The basis of the withholding tax.</param>
/// <param name="Tax">The withholding tax.</param>
/// <param name="SocialContributions">The mandatory social contributions the employer reports.</param>
/// <param name="Payslips">The number of payslips.</param>
public sealed record FrontierWithholdingAmounts(decimal Gross, decimal Basis, decimal Tax, decimal SocialContributions, int Payslips)
{
    /// <summary>Gets the amounts of no payslip.</summary>
    public static FrontierWithholdingAmounts None { get; } = new(0m, 0m, 0m, 0m, 0);
}
