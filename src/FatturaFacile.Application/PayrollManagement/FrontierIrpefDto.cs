// <copyright file="FrontierIrpefDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The IRPEF of an Art. 165 statement.</summary>
public sealed record FrontierIrpefDto
{
    /// <summary>Gets the IRPEF due before the credit in euro.</summary>
    public string GrossDueEur { get; init; } = "0.00";

    /// <summary>Gets the IRPEF attributable to the cross-border income in euro.</summary>
    public string AttributableEur { get; init; } = "0.00";

    /// <summary>Gets the tax of every bracket.</summary>
    public IReadOnlyList<FrontierBracketDto> Brackets { get; init; } = [];
}
