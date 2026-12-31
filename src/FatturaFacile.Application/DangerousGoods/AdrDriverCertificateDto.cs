// <copyright file="AdrDriverCertificateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>The ADR certificate of a driver.</summary>
public sealed record AdrDriverCertificateDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the EmployeeId value.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the DriverName value.</summary>
    public string DriverName { get; init; } = string.Empty;

    /// <summary>Gets the CfpAdrNumber value.</summary>
    public string CfpAdrNumber { get; init; } = string.Empty;

    /// <summary>Gets the CfpAdrClasses value.</summary>
    public IReadOnlyList<string> CfpAdrClasses { get; init; } = [];

    /// <summary>Gets the CfpAdrExpiryDate value.</summary>
    public DateOnly CfpAdrExpiryDate { get; init; }

    /// <summary>Gets a value indicating whether the IsExpired value.</summary>
    public bool IsExpired { get; init; }
}
