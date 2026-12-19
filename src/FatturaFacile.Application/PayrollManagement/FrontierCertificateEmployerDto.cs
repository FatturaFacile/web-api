// <copyright file="FrontierCertificateEmployerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The employer of a salary certificate.</summary>
public sealed record FrontierCertificateEmployerDto
{
    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the company identification number.</summary>
    public string? Uid { get; init; }
}
