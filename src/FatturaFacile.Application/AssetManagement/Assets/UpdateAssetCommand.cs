// <copyright file="UpdateAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>
/// Changes the descriptive, warranty and insurance data of an asset: only the fields sent change, the values change only through
/// the lifecycle operations (Laravel "UpdateFixedAssetRequest").
/// </summary>
public sealed record UpdateAssetCommand : ICommand<ManagedAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the asset.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name (up to 255 characters).</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the description (up to 5000 characters).</summary>
    public Optional<string?> Description { get; init; }

    /// <summary>Gets the serial number (up to 100 characters).</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the barcode of the tag (up to 100 characters).</summary>
    public Optional<string?> BarcodeTag { get; init; }

    /// <summary>Gets the physical condition.</summary>
    public Optional<string?> Condition { get; init; }

    /// <summary>Gets the operational class.</summary>
    public Optional<Guid?> AssetClassId { get; init; }

    /// <summary>Gets the replacement cost.</summary>
    public Optional<decimal?> ReplacementCost { get; init; }

    /// <summary>Gets the end of the warranty.</summary>
    public Optional<DateOnly?> WarrantyExpiryDate { get; init; }

    /// <summary>Gets the warranty provider (up to 150 characters).</summary>
    public Optional<string?> WarrantyProvider { get; init; }

    /// <summary>Gets the insurance provider (up to 150 characters).</summary>
    public Optional<string?> InsuranceProvider { get; init; }

    /// <summary>Gets the insurance policy number (up to 100 characters).</summary>
    public Optional<string?> InsurancePolicyNumber { get; init; }

    /// <summary>Gets the insured value.</summary>
    public Optional<decimal?> InsuredValue { get; init; }

    /// <summary>Gets the end of the insurance.</summary>
    public Optional<DateOnly?> InsuranceExpiryDate { get; init; }

    /// <summary>Gets the technical specifications, a JSON object.</summary>
    public Optional<IReadOnlyDictionary<string, JsonElement>?> Specifications { get; init; }
}
