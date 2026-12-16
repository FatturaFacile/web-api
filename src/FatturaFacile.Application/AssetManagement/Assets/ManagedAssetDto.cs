// <copyright file="ManagedAssetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.AssetManagement.Assets;

/// <summary>A fixed asset with its lifecycle status, values (decimal strings) and coverage data (Laravel "FixedAssetResource").</summary>
public sealed record ManagedAssetDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the barcode of the tag.</summary>
    public string? BarcodeTag { get; init; }

    /// <summary>Gets the serial number.</summary>
    public string? SerialNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the description.</summary>
    public string? Description { get; init; }

    /// <summary>Gets the category.</summary>
    public Guid CategoryId { get; init; }

    /// <summary>Gets the operational class.</summary>
    public Guid? AssetClassId { get; init; }

    /// <summary>Gets the location.</summary>
    public Guid? LocationId { get; init; }

    /// <summary>Gets the parent asset.</summary>
    public Guid? ParentAssetId { get; init; }

    /// <summary>Gets the custodian user.</summary>
    public Guid? CustodianUserId { get; init; }

    /// <summary>Gets the project.</summary>
    public Guid? ProjectId { get; init; }

    /// <summary>Gets the cost center.</summary>
    public Guid? CostCenterId { get; init; }

    /// <summary>Gets the supplier.</summary>
    public Guid? SupplierId { get; init; }

    /// <summary>Gets the purchase order.</summary>
    public Guid? PurchaseOrderId { get; init; }

    /// <summary>Gets the supplier invoice.</summary>
    public Guid? PurchaseInvoiceId { get; init; }

    /// <summary>Gets the number of the supplier invoice.</summary>
    public string? PurchaseInvoiceNumber { get; init; }

    /// <summary>Gets the supplier invoice line.</summary>
    public Guid? PurchaseInvoiceLineId { get; init; }

    /// <summary>Gets the purchase order item.</summary>
    public Guid? PurchaseOrderItemId { get; init; }

    /// <summary>Gets the lifecycle status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the physical condition.</summary>
    public string Condition { get; init; } = string.Empty;

    /// <summary>Gets how the asset was acquired.</summary>
    public string AcquisitionType { get; init; } = string.Empty;

    /// <summary>Gets the acquisition date.</summary>
    public DateOnly? AcquisitionDate { get; init; }

    /// <summary>Gets the capitalization date.</summary>
    public DateOnly? CapitalizationDate { get; init; }

    /// <summary>Gets the commissioning date.</summary>
    public DateOnly? CommissioningDate { get; init; }

    /// <summary>Gets the in service date.</summary>
    public DateOnly? InServiceDate { get; init; }

    /// <summary>Gets the date the depreciation starts.</summary>
    public DateOnly? DepreciationStartDate { get; init; }

    /// <summary>Gets the retirement date.</summary>
    public DateOnly? RetirementDate { get; init; }

    /// <summary>Gets the disposal date.</summary>
    public DateOnly? DisposalDate { get; init; }

    /// <summary>Gets the currency.</summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>Gets the acquisition cost.</summary>
    public string AcquisitionCost { get; init; } = "0.00";

    /// <summary>Gets the capitalized cost.</summary>
    public string CapitalizedCost { get; init; } = "0.00";

    /// <summary>Gets the salvage value.</summary>
    public string SalvageValue { get; init; } = "0.00";

    /// <summary>Gets the depreciable base.</summary>
    public string DepreciableBase { get; init; } = "0.00";

    /// <summary>Gets the accumulated depreciation.</summary>
    public string AccumulatedDepreciation { get; init; } = "0.00";

    /// <summary>Gets the total of the impairment losses.</summary>
    public string ImpairmentLossTotal { get; init; } = "0.00";

    /// <summary>Gets the total of the revaluation surplus.</summary>
    public string RevaluationSurplusTotal { get; init; } = "0.00";

    /// <summary>Gets the carrying amount.</summary>
    public string CarryingAmount { get; init; } = "0.00";

    /// <summary>Gets the replacement cost.</summary>
    public string ReplacementCost { get; init; } = "0.00";

    /// <summary>Gets the depreciation method.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the useful life in years.</summary>
    public int UsefulLifeYears { get; init; }

    /// <summary>Gets the useful life in months.</summary>
    public int UsefulLifeMonths { get; init; }

    /// <summary>Gets the yearly depreciation rate in percent.</summary>
    public string DepreciationRatePercent { get; init; } = "0.00";

    /// <summary>Gets the declining balance factor.</summary>
    public string? DecliningBalanceFactor { get; init; }

    /// <summary>Gets the first year convention.</summary>
    public string? ProRataConvention { get; init; }

    /// <summary>Gets the expected units.</summary>
    public string TotalExpectedUnits { get; init; } = "0.00";

    /// <summary>Gets the consumed units.</summary>
    public string ConsumedUnits { get; init; } = "0.00";

    /// <summary>Gets the date of the last depreciation.</summary>
    public DateOnly? LastDepreciationDate { get; init; }

    /// <summary>Gets a value indicating whether the asset depreciates.</summary>
    public bool IsDepreciable { get; init; }

    /// <summary>Gets a value indicating whether the asset is fully depreciated.</summary>
    public bool IsFullyDepreciated { get; init; }

    /// <summary>Gets the approval status.</summary>
    public string ApprovalStatus { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether an approval workflow locks the asset.</summary>
    public bool IsLocked { get; init; }

    /// <summary>Gets the fiscal jurisdiction.</summary>
    public string? FiscalJurisdiction { get; init; }

    /// <summary>Gets the fiscal rate.</summary>
    public Guid? FiscalRateId { get; init; }

    /// <summary>Gets the fiscal sector code.</summary>
    public string? FiscalSectorCode { get; init; }

    /// <summary>Gets the incentive regime.</summary>
    public string IncentiveRegime { get; init; } = "none";

    /// <summary>Gets the incentive rate in percent.</summary>
    public string? IncentiveRatePercent { get; init; }

    /// <summary>Gets the years the incentive is spread over.</summary>
    public int? IncentiveInstallmentYears { get; init; }

    /// <summary>Gets the date the asset was interconnected.</summary>
    public DateOnly? IncentiveInterconnectionDate { get; init; }

    /// <summary>Gets the total tax credit of the incentive.</summary>
    public string? IncentiveTaxCreditTotal { get; init; }

    /// <summary>Gets the base of the extra fiscal deduction.</summary>
    public string? IncentiveExtraDeductionBase { get; init; }

    /// <summary>Gets a value indicating whether the asset was expensed at once.</summary>
    public bool ImmediateExpensingApplied { get; init; }

    /// <summary>Gets the end of the warranty.</summary>
    public DateOnly? WarrantyExpiryDate { get; init; }

    /// <summary>Gets the warranty provider.</summary>
    public string? WarrantyProvider { get; init; }

    /// <summary>Gets the insurance provider.</summary>
    public string? InsuranceProvider { get; init; }

    /// <summary>Gets the insurance policy number.</summary>
    public string? InsurancePolicyNumber { get; init; }

    /// <summary>Gets the insured value.</summary>
    public string? InsuredValue { get; init; }

    /// <summary>Gets the end of the insurance.</summary>
    public DateOnly? InsuranceExpiryDate { get; init; }

    /// <summary>Gets the technical specifications.</summary>
    public JsonElement? Specifications { get; init; }

    /// <summary>Gets the creation time.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets the last change time.</summary>
    public DateTime? UpdatedAt { get; init; }
}
