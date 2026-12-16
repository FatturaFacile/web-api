// <copyright file="AcquireAssetCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>Registers an asset from a supplier invoice line or a purchase order item (Laravel "AcquireAssetRequest").</summary>
public sealed record AcquireAssetCommand : ICommand<ManagedAssetDto>, ITransactionalRequest
{
    /// <summary>Gets the kind of purchase document: passive_invoice_line or purchase_order_item.</summary>
    public Optional<string?> SourceType { get; init; }

    /// <summary>Gets the purchase document line.</summary>
    public Optional<Guid?> SourceId { get; init; }

    /// <summary>Gets the category.</summary>
    public Optional<Guid?> CategoryId { get; init; }

    /// <summary>Gets the name; the description of the line when left out.</summary>
    public Optional<string?> Name { get; init; }

    /// <summary>Gets the operational class.</summary>
    public Optional<Guid?> AssetClassId { get; init; }

    /// <summary>Gets the location.</summary>
    public Optional<Guid?> LocationId { get; init; }

    /// <summary>Gets the custodian, a member of the company.</summary>
    public Optional<Guid?> CustodianUserId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Optional<Guid?> CostCenterId { get; init; }

    /// <summary>Gets the serial number (up to 100 characters).</summary>
    public Optional<string?> SerialNumber { get; init; }

    /// <summary>Gets the salvage value; the percentage of the category when left out.</summary>
    public Optional<decimal?> SalvageValue { get; init; }

    /// <summary>Gets the useful life in years (1 to 100); the one of the category when left out.</summary>
    public Optional<int?> UsefulLifeYears { get; init; }

    /// <summary>Gets the end of the warranty.</summary>
    public Optional<DateOnly?> WarrantyExpiryDate { get; init; }

    /// <summary>Gets a value indicating whether the asset is capitalized at once (not available yet).</summary>
    public Optional<bool?> Capitalize { get; init; }

    /// <summary>Gets the capitalization date.</summary>
    public Optional<DateOnly?> CapitalizationDate { get; init; }

    /// <summary>Gets the in service date.</summary>
    public Optional<DateOnly?> InServiceDate { get; init; }

    /// <summary>Gets a value indicating whether the capitalization is posted to the ledger.</summary>
    public Optional<bool?> AutoPostToGl { get; init; }

    /// <summary>Gets the fiscal jurisdiction, CH or IT.</summary>
    public Optional<string?> FiscalJurisdiction { get; init; }

    /// <summary>Gets the fiscal rate the asset follows.</summary>
    public Optional<Guid?> FiscalRateId { get; init; }

    /// <summary>Gets the fiscal sector code (up to 40 characters).</summary>
    public Optional<string?> FiscalSectorCode { get; init; }

    /// <summary>Gets the incentive regime.</summary>
    public Optional<string?> IncentiveRegime { get; init; }

    /// <summary>Gets the incentive rate in percent (0 to 500, four decimals).</summary>
    public Optional<decimal?> IncentiveRatePercent { get; init; }

    /// <summary>Gets the years the incentive is spread over (1 to 20).</summary>
    public Optional<int?> IncentiveInstallmentYears { get; init; }

    /// <summary>Gets the date the asset was interconnected.</summary>
    public Optional<DateOnly?> IncentiveInterconnectionDate { get; init; }

    /// <summary>Gets a value indicating whether the asset was expensed at once.</summary>
    public Optional<bool?> ImmediateExpensingApplied { get; init; }
}
