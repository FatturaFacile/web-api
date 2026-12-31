// <copyright file="AeoAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Entry of the AEO audit log.
/// </summary>
public sealed class AeoAuditDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the audit type.</summary>
    public string AuditType { get; set; } = string.Empty;

    /// <summary>Gets or sets the audit date.</summary>
    public DateOnly AuditDate { get; set; }

    /// <summary>Gets or sets the MRN lot.</summary>
    public Guid? MrnLotId { get; set; }

    /// <summary>Gets or sets the product.</summary>
    public Guid? ProductId { get; set; }

    /// <summary>Gets or sets the physical quantity.</summary>
    [FixedScaleDecimal(4)]
    public decimal WmsPhysicalQuantity { get; set; }

    /// <summary>Gets or sets the quantity of the customs book.</summary>
    [FixedScaleDecimal(4)]
    public decimal CustomsLedgerQuantity { get; set; }

    /// <summary>Gets or sets the difference.</summary>
    [FixedScaleDecimal(4)]
    public decimal DiscrepancyQuantity { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string DiscrepancyStatus { get; set; } = string.Empty;

    /// <summary>Gets or sets the partner or carrier.</summary>
    public string? PartnerOrCarrierName { get; set; }

    /// <summary>Gets or sets the AEO status of the partner.</summary>
    public string? PartnerAeoStatus { get; set; }

    /// <summary>Gets or sets a value indicating whether the seal was verified.</summary>
    public bool SecuritySealVerified { get; set; }

    /// <summary>Gets or sets the finding code or text.</summary>
    public string? Findings { get; set; }

    /// <summary>Gets or sets the corrective action.</summary>
    public string? CorrectiveAction { get; set; }

    /// <summary>Gets or sets the auditor.</summary>
    public Guid? AuditorUserId { get; set; }
}
