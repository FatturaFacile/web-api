// <copyright file="AuthorizationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// A warehouse authorization.
/// </summary>
public sealed class AuthorizationDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the warehouse.</summary>
    public Guid WarehouseId { get; set; }

    /// <summary>Gets or sets the authorization code.</summary>
    public string AuthorizationCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the customs office.</summary>
    public string CustomsOfficeCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the regime.</summary>
    public string RegimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the subtype.</summary>
    public string WarehouseSubtype { get; set; } = string.Empty;

    /// <summary>Gets or sets the guarantee reference.</summary>
    public string? CguGuaranteeReference { get; set; }

    /// <summary>Gets or sets the ceiling.</summary>
    [FixedScaleDecimal(2)]
    public decimal CguMaxCeilingAmount { get; set; }

    /// <summary>Gets or sets the guarantee in use.</summary>
    [FixedScaleDecimal(2)]
    public decimal CguUtilizedAmount { get; set; }

    /// <summary>Gets or sets the guarantee available.</summary>
    [FixedScaleDecimal(2)]
    public decimal CguAvailableAmount { get; set; }

    /// <summary>Gets or sets the share in use, in percent.</summary>
    public decimal CguUtilizationPercent { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = string.Empty;

    /// <summary>Gets or sets the AEO certificate.</summary>
    public string? AeoCertificateNumber { get; set; }

    /// <summary>Gets or sets the AEO status.</summary>
    public string AeoStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the next AEO audit.</summary>
    public DateOnly? AeoNextAuditDate { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether it is active.</summary>
    public bool IsActive { get; set; }
}
