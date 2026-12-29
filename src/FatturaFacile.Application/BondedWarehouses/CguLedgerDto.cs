// <copyright file="CguLedgerDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Responses;

namespace FatturaFacile.Application.BondedWarehouses;

/// <summary>
/// Entry of the guarantee ledger.
/// </summary>
public sealed class CguLedgerDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the authorization.</summary>
    public Guid AuthorizationId { get; set; }

    /// <summary>Gets or sets the reference type.</summary>
    public string ReferenceType { get; set; } = string.Empty;

    /// <summary>Gets or sets the reference.</summary>
    public Guid? ReferenceId { get; set; }

    /// <summary>Gets or sets the direction.</summary>
    public string MovementDirection { get; set; } = string.Empty;

    /// <summary>Gets or sets the duty.</summary>
    [FixedScaleDecimal(2)]
    public decimal DutyAmount { get; set; }

    /// <summary>Gets or sets the VAT.</summary>
    [FixedScaleDecimal(2)]
    public decimal VatAmount { get; set; }

    /// <summary>Gets or sets the signed change of the guarantee.</summary>
    [FixedScaleDecimal(2)]
    public decimal TotalCguDelta { get; set; }

    /// <summary>Gets or sets the guarantee in use after the entry.</summary>
    [FixedScaleDecimal(2)]
    public decimal RunningUtilizedBalance { get; set; }

    /// <summary>Gets or sets the available plafond after the entry.</summary>
    [FixedScaleDecimal(2)]
    public decimal RemainingPlafond { get; set; }

    /// <summary>Gets or sets when it was recorded.</summary>
    public DateTime RecordedAt { get; set; }
}
