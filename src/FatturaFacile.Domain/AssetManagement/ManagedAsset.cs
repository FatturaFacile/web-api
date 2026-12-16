// <copyright file="ManagedAsset.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AssetManagement;

/// <summary>
/// A fixed asset of the asset management module with its lifecycle, values, depreciation parameters, coverage and incentive data.
/// The Laravel table "eam_fixed_assets" (the older desktop "FixedAsset" is a different, simpler record).
/// </summary>
public sealed class ManagedAsset : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the owning company, or <see langword="null"/> when the asset is shared.</summary>
    public Guid? CompanyId { get; private set; }

    /// <summary>Gets or sets the category.</summary>
    public Guid CategoryId { get; set; }

    /// <summary>Gets or sets the operational class.</summary>
    public Guid? AssetClassId { get; set; }

    /// <summary>Gets or sets the location.</summary>
    public Guid? LocationId { get; set; }

    /// <summary>Gets or sets the parent asset.</summary>
    public Guid? ParentAssetId { get; set; }

    /// <summary>Gets or sets the custodian user.</summary>
    public Guid? CustodianUserId { get; set; }

    /// <summary>Gets or sets the project.</summary>
    public Guid? ProjectId { get; set; }

    /// <summary>Gets or sets the cost center.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the purchase order.</summary>
    public Guid? PurchaseOrderId { get; set; }

    /// <summary>Gets or sets the purchase order item the asset was registered from.</summary>
    public Guid? PurchaseOrderItemId { get; set; }

    /// <summary>Gets or sets the purchase receipt.</summary>
    public Guid? PurchaseReceiptId { get; set; }

    /// <summary>Gets or sets the supplier invoice.</summary>
    public Guid? PurchaseInvoiceId { get; set; }

    /// <summary>Gets or sets the number of the supplier invoice.</summary>
    public string? PurchaseInvoiceNumber { get; set; }

    /// <summary>Gets or sets the supplier invoice line the asset was registered from.</summary>
    public Guid? PurchaseInvoiceLineId { get; set; }

    /// <summary>Gets or sets the account the capitalization is credited to.</summary>
    public Guid? CapitalizationAccountId { get; set; }

    /// <summary>Gets or sets the inventory item.</summary>
    public Guid? InventoryItemId { get; set; }

    /// <summary>Gets or sets the asset number, unique per tenant (AST-YYYY-00001).</summary>
    public string AssetNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the barcode of the tag.</summary>
    public string? BarcodeTag { get; set; }

    /// <summary>Gets or sets the serial number.</summary>
    public string? SerialNumber { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the lifecycle status (see <see cref="AssetStatuses"/>).</summary>
    public string Status { get; set; } = AssetStatuses.Registered;

    /// <summary>Gets or sets the physical condition.</summary>
    public string Condition { get; set; } = "new";

    /// <summary>Gets or sets how the asset was acquired.</summary>
    public string AcquisitionType { get; set; } = "purchase";

    /// <summary>Gets or sets the acquisition date.</summary>
    public DateOnly? AcquisitionDate { get; set; }

    /// <summary>Gets or sets the capitalization date.</summary>
    public DateOnly? CapitalizationDate { get; set; }

    /// <summary>Gets or sets the commissioning date.</summary>
    public DateOnly? CommissioningDate { get; set; }

    /// <summary>Gets or sets the date the asset entered service.</summary>
    public DateOnly? InServiceDate { get; set; }

    /// <summary>Gets or sets the date the depreciation starts.</summary>
    public DateOnly? DepreciationStartDate { get; set; }

    /// <summary>Gets or sets the end of the warranty.</summary>
    public DateOnly? WarrantyExpiryDate { get; set; }

    /// <summary>Gets or sets the retirement date.</summary>
    public DateOnly? RetirementDate { get; set; }

    /// <summary>Gets or sets the disposal date.</summary>
    public DateOnly? DisposalDate { get; set; }

    /// <summary>Gets or sets the date of the last depreciation.</summary>
    public DateOnly? LastDepreciationDate { get; set; }

    /// <summary>Gets or sets the ISO 4217 currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the acquisition cost.</summary>
    public decimal AcquisitionCost { get; set; }

    /// <summary>Gets or sets the capitalized cost.</summary>
    public decimal CapitalizedCost { get; set; }

    /// <summary>Gets or sets the salvage value.</summary>
    public decimal SalvageValue { get; set; }

    /// <summary>Gets or sets the depreciable base.</summary>
    public decimal DepreciableBase { get; set; }

    /// <summary>Gets or sets the accumulated depreciation.</summary>
    public decimal AccumulatedDepreciation { get; set; }

    /// <summary>Gets or sets the total of the impairment losses.</summary>
    public decimal ImpairmentLossTotal { get; set; }

    /// <summary>Gets or sets the total of the revaluation surplus.</summary>
    public decimal RevaluationSurplusTotal { get; set; }

    /// <summary>Gets or sets the carrying amount.</summary>
    public decimal CarryingAmount { get; set; }

    /// <summary>Gets or sets the replacement cost.</summary>
    public decimal ReplacementCost { get; set; }

    /// <summary>Gets or sets the depreciation method.</summary>
    public string DepreciationMethod { get; set; } = "straight_line";

    /// <summary>Gets or sets the useful life in years.</summary>
    public int UsefulLifeYears { get; set; } = 5;

    /// <summary>Gets or sets the useful life in months.</summary>
    public int UsefulLifeMonths { get; set; } = 60;

    /// <summary>Gets or sets the yearly depreciation rate in percent.</summary>
    public decimal DepreciationRatePercent { get; set; }

    /// <summary>Gets or sets the declining balance factor.</summary>
    public decimal? DecliningBalanceFactor { get; set; }

    /// <summary>Gets or sets the first year convention.</summary>
    public string? ProRataConvention { get; set; }

    /// <summary>Gets or sets the units the asset is expected to produce in its life.</summary>
    public decimal TotalExpectedUnits { get; set; }

    /// <summary>Gets or sets the units consumed so far.</summary>
    public decimal ConsumedUnits { get; set; }

    /// <summary>Gets or sets a value indicating whether the asset depreciates.</summary>
    public bool IsDepreciable { get; set; } = true;

    /// <summary>Gets or sets a value indicating whether the asset is fully depreciated.</summary>
    public bool IsFullyDepreciated { get; set; }

    /// <summary>Gets or sets the workflow instance that locks the asset.</summary>
    public Guid? WorkflowInstanceId { get; set; }

    /// <summary>Gets or sets the approval status.</summary>
    public string ApprovalStatus { get; set; } = "not_required";

    /// <summary>Gets or sets a value indicating whether an approval workflow locks the asset.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the fiscal jurisdiction, CH or IT.</summary>
    public string? FiscalJurisdiction { get; set; }

    /// <summary>Gets or sets the fiscal rate the asset follows.</summary>
    public Guid? FiscalRateId { get; set; }

    /// <summary>Gets or sets the fiscal sector code.</summary>
    public string? FiscalSectorCode { get; set; }

    /// <summary>Gets or sets the incentive regime (see <see cref="AssetLookups.IncentiveRegimes"/>).</summary>
    public string IncentiveRegime { get; set; } = "none";

    /// <summary>Gets or sets the incentive rate in percent.</summary>
    public decimal? IncentiveRatePercent { get; set; }

    /// <summary>Gets or sets the years the incentive is spread over.</summary>
    public int? IncentiveInstallmentYears { get; set; }

    /// <summary>Gets or sets the date the asset was interconnected.</summary>
    public DateOnly? IncentiveInterconnectionDate { get; set; }

    /// <summary>Gets or sets the total tax credit of the incentive.</summary>
    public decimal? IncentiveTaxCreditTotal { get; set; }

    /// <summary>Gets or sets the base of the extra fiscal deduction.</summary>
    public decimal? IncentiveExtraDeductionBase { get; set; }

    /// <summary>Gets or sets a value indicating whether the asset was expensed at once.</summary>
    public bool ImmediateExpensingApplied { get; set; }

    /// <summary>Gets or sets the warranty provider.</summary>
    public string? WarrantyProvider { get; set; }

    /// <summary>Gets or sets when the warranty expiry alert was sent.</summary>
    public DateTime? WarrantyAlertedAt { get; set; }

    /// <summary>Gets or sets the insurance provider.</summary>
    public string? InsuranceProvider { get; set; }

    /// <summary>Gets or sets the insurance policy number.</summary>
    public string? InsurancePolicyNumber { get; set; }

    /// <summary>Gets or sets the insured value.</summary>
    public decimal? InsuredValue { get; set; }

    /// <summary>Gets or sets the end of the insurance.</summary>
    public DateOnly? InsuranceExpiryDate { get; set; }

    /// <summary>Gets or sets when the insurance expiry alert was sent.</summary>
    public DateTime? InsuranceAlertedAt { get; set; }

    /// <summary>Gets or sets the technical specifications, a JSON object.</summary>
    public string? SpecificationsJson { get; set; }

    /// <summary>Gets or sets the free metadata, a JSON object.</summary>
    public string? MetadataJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;
}
