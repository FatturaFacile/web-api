// <copyright file="FrontierCertificateBoxesDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The amounts of a salary certificate in Swiss francs.</summary>
public sealed record FrontierCertificateBoxesDto
{
    /// <summary>Gets the gross salary.</summary>
    public string GrossChf { get; init; } = "0.00";

    /// <summary>Gets the mandatory social contributions.</summary>
    public string SocialChf { get; init; } = "0.00";

    /// <summary>Gets the withholding tax.</summary>
    public string WithholdingTaxChf { get; init; } = "0.00";

    /// <summary>Gets the net salary.</summary>
    public string NetChf { get; init; } = "0.00";
}
