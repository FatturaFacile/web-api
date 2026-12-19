// <copyright file="FrontierCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data of the Swiss salary certificate with the box 15 annotations on the frontier regime.</summary>
public sealed record FrontierCertificateDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the employee.</summary>
    public FrontierCertificateEmployeeDto Employee { get; init; } = new();

    /// <summary>Gets the employer.</summary>
    public FrontierCertificateEmployerDto Employer { get; init; } = new();

    /// <summary>Gets the period.</summary>
    public FrontierCertificatePeriodDto Period { get; init; } = new();

    /// <summary>Gets the amounts.</summary>
    public FrontierCertificateBoxesDto Boxes { get; init; } = new();

    /// <summary>Gets the remarks of box 15.</summary>
    [JsonPropertyName("box_15")]
    public FrontierBox15Dto Box15 { get; init; } = new();
}
