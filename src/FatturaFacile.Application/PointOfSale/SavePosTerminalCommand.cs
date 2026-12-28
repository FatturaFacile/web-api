// <copyright file="SavePosTerminalCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Serialization;
using MediatR;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>Creates a till, or updates it when <see cref="Id"/> is set (only the values sent are changed).</summary>
public sealed class SavePosTerminalCommand : IRequest<PosTerminalDto>
{
    private readonly HashSet<string> _sent = [with(StringComparer.Ordinal)];

    /// <summary>Gets the till to update, or null to create one.</summary>
    [JsonIgnore]
    public Guid? Id { get; private set; }

    /// <summary>Gets the code, unique in the tenant.</summary>
    public string? TerminalCode { get; init; }

    /// <summary>Gets the name.</summary>
    public string? Name { get; init; }

    /// <summary>Gets the warehouse.</summary>
    public Guid? WarehouseId { get; init; }

    /// <summary>Gets the offline selling flag.</summary>
    public bool? AllowOfflineMode { get; init; }

    /// <summary>Gets "IT" or "CH".</summary>
    public string? Jurisdiction { get; init; }

    /// <summary>Gets the in-use flag.</summary>
    public bool? IsActive { get; init; }

    /// <summary>Gets the issuing company; sending null clears it.</summary>
    public Guid? LegalEntityId
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(LegalEntityId));
        }
    }

    /// <summary>Gets a value indicating whether <see cref="LegalEntityId"/> was sent.</summary>
    [JsonIgnore]
    public bool HasLegalEntityId => _sent.Contains(nameof(LegalEntityId));

    /// <summary>Gets the default price list; sending null clears it.</summary>
    public Guid? DefaultPriceListId
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(DefaultPriceListId));
        }
    }

    /// <summary>Gets a value indicating whether <see cref="DefaultPriceListId"/> was sent.</summary>
    [JsonIgnore]
    public bool HasDefaultPriceListId => _sent.Contains(nameof(DefaultPriceListId));

    /// <summary>Gets the fiscal device; sending null clears it.</summary>
    public Guid? FiscalDeviceId
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(FiscalDeviceId));
        }
    }

    /// <summary>Gets a value indicating whether <see cref="FiscalDeviceId"/> was sent.</summary>
    [JsonIgnore]
    public bool HasFiscalDeviceId => _sent.Contains(nameof(FiscalDeviceId));

    /// <summary>Gets the settings document; sending null clears it.</summary>
    public PosTerminalSettingsInput? Settings
    {
        get;
        init
        {
            field = value;
            _ = _sent.Add(nameof(Settings));
        }
    }

    /// <summary>Gets a value indicating whether <see cref="Settings"/> was sent.</summary>
    [JsonIgnore]
    public bool HasSettings => _sent.Contains(nameof(Settings));

    /// <summary>Addresses the command to an existing till.</summary>
    /// <param name="id">The till.</param>
    /// <returns>The same command, for chaining.</returns>
    public SavePosTerminalCommand For(Guid id)
    {
        Id = id;
        return this;
    }
}
