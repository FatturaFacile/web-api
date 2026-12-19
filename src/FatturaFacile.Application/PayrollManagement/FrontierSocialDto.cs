// <copyright file="FrontierSocialDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The Swiss social contributions of a payslip, as positive amounts in CHF.</summary>
public sealed record FrontierSocialDto
{
    /// <summary>Gets the AVS/AI/IPG contribution.</summary>
    public string Avs { get; init; } = "0.00";

    /// <summary>Gets the AD contribution.</summary>
    public string Alv { get; init; } = "0.00";

    /// <summary>Gets the non-occupational accident insurance.</summary>
    public string Nbu { get; init; } = "0.00";

    /// <summary>Gets the daily sickness allowance insurance.</summary>
    public string Ijm { get; init; } = "0.00";

    /// <summary>Gets the pension fund contribution.</summary>
    public string Bvg { get; init; } = "0.00";

    /// <summary>Gets the total.</summary>
    public string Total { get; init; } = "0.00";
}
