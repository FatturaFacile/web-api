// <copyright file="FrontierCertificatePeriodDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The period of a salary certificate.</summary>
public sealed record FrontierCertificatePeriodDto
{
    /// <summary>Gets the first day, as yyyy-MM-dd.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day, as yyyy-MM-dd.</summary>
    public string To { get; init; } = string.Empty;
}
