// <copyright file="CreateCustomsPortalShipmentRequestCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Customs.Dossiers;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Portal.Common;

namespace FatturaFacile.Application.Customs.Portal;

/// <summary>A customer asks for a shipment through the portal.</summary>
public sealed record CreateCustomsPortalShipmentRequestCommand : ICommand<CustomsShipmentRequestDto>
{
    /// <summary>Gets the secret of the link.</summary>
    public string Token { get; init; } = string.Empty;

    /// <summary>Gets who calls.</summary>
    public PortalClientInfo Client { get; init; } = new();

    /// <summary>Gets the type of service.</summary>
    public Optional<string?> ServiceType { get; init; }

    /// <summary>Gets "import", "export" or "transit".</summary>
    public Optional<string?> Direction { get; init; }

    /// <summary>Gets the country of origin.</summary>
    public Optional<string?> OriginCountry { get; init; }

    /// <summary>Gets the country of destination.</summary>
    public Optional<string?> DestinationCountry { get; init; }

    /// <summary>Gets the gross weight in kilograms.</summary>
    public Optional<decimal?> GrossWeightKg { get; init; }

    /// <summary>Gets the volume in cubic metres.</summary>
    public Optional<decimal?> VolumeM3 { get; init; }

    /// <summary>Gets the number of packages.</summary>
    public Optional<int?> Packages { get; init; }

    /// <summary>Gets the day of the pick-up.</summary>
    public Optional<DateOnly?> PickupOn { get; init; }

    /// <summary>Gets the notes.</summary>
    public Optional<string?> Notes { get; init; }
}
