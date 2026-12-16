// <copyright file="ManagedAssetConfiguration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Platform;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace FatturaFacile.Infrastructure.Persistence.Configurations;

/// <summary>Maps <see cref="ManagedAsset"/> to the Laravel table "eam_fixed_assets".</summary>
public sealed class ManagedAssetConfiguration : IEntityTypeConfiguration<ManagedAsset>
{
    /// <inheritdoc/>
    public void Configure(EntityTypeBuilder<ManagedAsset> builder)
    {
        ArgumentNullException.ThrowIfNull(builder);
        _ = builder.ToTable("eam_fixed_assets");
        EnterpriseEntityMapping.MapEnterpriseColumns(builder);
        _ = builder.Property(e => e.TenantId);
        _ = builder.Property(e => e.CompanyId);
        _ = builder.Property(e => e.CategoryId).IsRequired();
        _ = builder.Property(e => e.AssetClassId);
        _ = builder.Property(e => e.LocationId);
        _ = builder.Property(e => e.ParentAssetId);
        _ = builder.Property(e => e.CustodianUserId);
        _ = builder.Property(e => e.ProjectId);
        _ = builder.Property(e => e.CostCenterId);
        _ = builder.Property(e => e.SupplierId);
        _ = builder.Property(e => e.PurchaseOrderId);
        _ = builder.Property(e => e.PurchaseOrderItemId);
        _ = builder.Property(e => e.PurchaseReceiptId);
        _ = builder.Property(e => e.PurchaseInvoiceId);
        _ = builder.Property(e => e.PurchaseInvoiceNumber).HasMaxLength(100);
        _ = builder.Property(e => e.PurchaseInvoiceLineId);
        _ = builder.Property(e => e.CapitalizationAccountId);
        _ = builder.Property(e => e.InventoryItemId);
        _ = builder.Property(e => e.AssetNumber).HasMaxLength(60).IsRequired();
        _ = builder.Property(e => e.BarcodeTag).HasMaxLength(100);
        _ = builder.Property(e => e.SerialNumber).HasMaxLength(100);
        _ = builder.Property(e => e.Name).HasMaxLength(255).IsRequired();
        _ = builder.Property(e => e.Description);
        _ = builder.Property(e => e.Status).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.Condition).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AcquisitionType).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.AcquisitionDate);
        _ = builder.Property(e => e.CapitalizationDate);
        _ = builder.Property(e => e.CommissioningDate);
        _ = builder.Property(e => e.InServiceDate);
        _ = builder.Property(e => e.DepreciationStartDate);
        _ = builder.Property(e => e.WarrantyExpiryDate);
        _ = builder.Property(e => e.RetirementDate);
        _ = builder.Property(e => e.DisposalDate);
        _ = builder.Property(e => e.LastDepreciationDate);
        _ = builder.Property(e => e.Currency).HasMaxLength(3).IsRequired();
        _ = builder.Property(e => e.AcquisitionCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.CapitalizedCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.SalvageValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.DepreciableBase).HasPrecision(15, 2);
        _ = builder.Property(e => e.AccumulatedDepreciation).HasPrecision(15, 2);
        _ = builder.Property(e => e.ImpairmentLossTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.RevaluationSurplusTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.CarryingAmount).HasPrecision(15, 2);
        _ = builder.Property(e => e.ReplacementCost).HasPrecision(15, 2);
        _ = builder.Property(e => e.DepreciationMethod).HasMaxLength(50).IsRequired();
        _ = builder.Property(e => e.UsefulLifeYears);
        _ = builder.Property(e => e.UsefulLifeMonths);
        _ = builder.Property(e => e.DepreciationRatePercent).HasPrecision(6, 2);
        _ = builder.Property(e => e.DecliningBalanceFactor).HasPrecision(6, 4);
        _ = builder.Property(e => e.ProRataConvention).HasMaxLength(20);
        _ = builder.Property(e => e.TotalExpectedUnits).HasPrecision(15, 2);
        _ = builder.Property(e => e.ConsumedUnits).HasPrecision(15, 2);
        _ = builder.Property(e => e.IsDepreciable);
        _ = builder.Property(e => e.IsFullyDepreciated);
        _ = builder.Property(e => e.WorkflowInstanceId);
        _ = builder.Property(e => e.ApprovalStatus).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IsLocked);
        _ = builder.Property(e => e.FiscalJurisdiction).HasMaxLength(5);
        _ = builder.Property(e => e.FiscalRateId);
        _ = builder.Property(e => e.FiscalSectorCode).HasMaxLength(40);
        _ = builder.Property(e => e.IncentiveRegime).HasMaxLength(40).IsRequired();
        _ = builder.Property(e => e.IncentiveRatePercent).HasPrecision(7, 4);
        _ = builder.Property(e => e.IncentiveInstallmentYears);
        _ = builder.Property(e => e.IncentiveInterconnectionDate);
        _ = builder.Property(e => e.IncentiveTaxCreditTotal).HasPrecision(15, 2);
        _ = builder.Property(e => e.IncentiveExtraDeductionBase).HasPrecision(15, 2);
        _ = builder.Property(e => e.ImmediateExpensingApplied);
        _ = builder.Property(e => e.WarrantyProvider).HasMaxLength(150);
        _ = builder.Property(e => e.WarrantyAlertedAt);
        _ = builder.Property(e => e.InsuranceProvider).HasMaxLength(150);
        _ = builder.Property(e => e.InsurancePolicyNumber).HasMaxLength(100);
        _ = builder.Property(e => e.InsuredValue).HasPrecision(15, 2);
        _ = builder.Property(e => e.InsuranceExpiryDate);
        _ = builder.Property(e => e.InsuranceAlertedAt);
        _ = builder.Property(e => e.SpecificationsJson);
        _ = builder.Property(e => e.MetadataJson);
        _ = builder.HasOne<Tenant>().WithMany().HasForeignKey(e => e.TenantId).OnDelete(DeleteBehavior.Cascade);
        _ = builder.HasOne<AssetCategory>().WithMany().HasForeignKey(e => e.CategoryId).OnDelete(DeleteBehavior.Restrict);
        _ = builder.HasIndex(e => new { e.TenantId, e.AssetNumber }).IsUnique();
        _ = builder.HasIndex(e => new { e.TenantId, e.Status });
        _ = builder.HasIndex(e => e.PurchaseInvoiceLineId);
        _ = builder.HasIndex(e => e.PurchaseOrderItemId);
        _ = builder.HasIndex(e => e.BarcodeTag);
        _ = builder.HasIndex(e => e.SerialNumber);
    }
}
