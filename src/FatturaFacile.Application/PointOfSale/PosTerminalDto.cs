// <copyright file="PosTerminalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A till as returned by the API.</summary>
public sealed record PosTerminalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the code.</summary>
    public string TerminalCode { get; init; } = string.Empty;

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the issuing company.</summary>
    public Guid? LegalEntityId { get; init; }

    /// <summary>Gets the default price list.</summary>
    public Guid? DefaultPriceListId { get; init; }

    /// <summary>Gets the fiscal device.</summary>
    public Guid? FiscalDeviceId { get; init; }

    /// <summary>Gets a value indicating whether offline selling is allowed.</summary>
    public bool AllowOfflineMode { get; init; }

    /// <summary>Gets the jurisdiction.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the effective settings.</summary>
    public PosTerminalSettings? Settings { get; init; }

    /// <summary>Gets a value indicating whether the till is in use.</summary>
    public bool IsActive { get; init; }

    /// <summary>Gets the shift holding the till.</summary>
    public Guid? OpenSessionId { get; init; }
}
