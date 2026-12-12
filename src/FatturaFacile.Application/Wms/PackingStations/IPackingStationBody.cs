// <copyright file="IPackingStationBody.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.PackingStations;

/// <summary>
/// The fields shared by the create and the update of a packing station.
/// </summary>
public interface IPackingStationBody
{
    /// <summary>Gets the code, unique in the company.</summary>
    public Optional<string?> Code { get; }

    /// <summary>Gets the name.</summary>
    public Optional<string?> Name { get; }

    /// <summary>Gets the scale mode; "manual" when not sent on create.</summary>
    public Optional<string?> ScaleMode { get; }

    /// <summary>Gets the "host:port" of the network scale.</summary>
    public Optional<string?> ScaleEndpoint { get; }

    /// <summary>Gets the label printer.</summary>
    public Optional<string?> LabelPrinterName { get; }

    /// <summary>Gets the document printer.</summary>
    public Optional<string?> DocPrinterName { get; }

    /// <summary>Gets whether the station is usable; true when not sent on create.</summary>
    public Optional<bool?> IsActive { get; }
}
