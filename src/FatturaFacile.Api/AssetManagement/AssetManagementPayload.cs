// <copyright file="AssetManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Locations;
using FluentValidation;

namespace FatturaFacile.Api.AssetManagement;

/// <summary>Reads the JSON bodies of the asset management forms, reporting values of the wrong type with the validation errors.</summary>
public static class AssetManagementPayload
{
    /// <summary>Reads a new asset category.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateCategoryCommand> CategoryAsync(JsonElement body, IValidator<CreateCategoryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCategoryCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            AssetType = reader.ReadString(body, "asset_type"),
            DepreciationMethod = reader.ReadString(body, "depreciation_method"),
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years"),
            StatutoryRatePercent = reader.ReadDecimal(body, "statutory_rate_percent"),
            SalvageValuePercent = reader.ReadDecimal(body, "salvage_value_percent"),
            ProRataConvention = reader.ReadString(body, "pro_rata_convention"),
            DecliningBalanceFactor = reader.ReadDecimal(body, "declining_balance_factor"),
            FiscalDepreciationMethod = reader.ReadString(body, "fiscal_depreciation_method"),
            FiscalRatePercent = reader.ReadDecimal(body, "fiscal_rate_percent"),
            FiscalUsefulLifeYears = reader.ReadInt(body, "fiscal_useful_life_years"),
            FiscalProRataConvention = reader.ReadString(body, "fiscal_pro_rata_convention"),
            RateReference = reader.ReadString(body, "rate_reference"),
            GlAssetAccountCode = reader.ReadString(body, "gl_asset_account_code"),
            GlAccumulatedDepreciationCode = reader.ReadString(body, "gl_accumulated_depreciation_code"),
            GlDepreciationExpenseCode = reader.ReadString(body, "gl_depreciation_expense_code"),
            GlImpairmentAccountCode = reader.ReadString(body, "gl_impairment_account_code"),
            GlRevaluationReserveCode = reader.ReadString(body, "gl_revaluation_reserve_code"),
            GlDisposalGainLossCode = reader.ReadString(body, "gl_disposal_gain_loss_code"),
            GlDisposalLossCode = reader.ReadString(body, "gl_disposal_loss_code"),
            GlDisposalProceedsCode = reader.ReadString(body, "gl_disposal_proceeds_code"),
            GlClearingAccountCode = reader.ReadString(body, "gl_clearing_account_code"),
            IsDepreciable = reader.ReadBoolean(body, "is_depreciable"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an asset category.</summary>
    /// <param name="id">The category.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateCategoryCommand> CategoryChangeAsync(Guid id, JsonElement body, IValidator<UpdateCategoryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateCategoryCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            AssetType = reader.ReadString(body, "asset_type"),
            DepreciationMethod = reader.ReadString(body, "depreciation_method"),
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years"),
            StatutoryRatePercent = reader.ReadDecimal(body, "statutory_rate_percent"),
            SalvageValuePercent = reader.ReadDecimal(body, "salvage_value_percent"),
            ProRataConvention = reader.ReadString(body, "pro_rata_convention"),
            DecliningBalanceFactor = reader.ReadDecimal(body, "declining_balance_factor"),
            FiscalDepreciationMethod = reader.ReadString(body, "fiscal_depreciation_method"),
            FiscalRatePercent = reader.ReadDecimal(body, "fiscal_rate_percent"),
            FiscalUsefulLifeYears = reader.ReadInt(body, "fiscal_useful_life_years"),
            FiscalProRataConvention = reader.ReadString(body, "fiscal_pro_rata_convention"),
            RateReference = reader.ReadString(body, "rate_reference"),
            GlAssetAccountCode = reader.ReadString(body, "gl_asset_account_code"),
            GlAccumulatedDepreciationCode = reader.ReadString(body, "gl_accumulated_depreciation_code"),
            GlDepreciationExpenseCode = reader.ReadString(body, "gl_depreciation_expense_code"),
            GlImpairmentAccountCode = reader.ReadString(body, "gl_impairment_account_code"),
            GlRevaluationReserveCode = reader.ReadString(body, "gl_revaluation_reserve_code"),
            GlDisposalGainLossCode = reader.ReadString(body, "gl_disposal_gain_loss_code"),
            GlDisposalLossCode = reader.ReadString(body, "gl_disposal_loss_code"),
            GlDisposalProceedsCode = reader.ReadString(body, "gl_disposal_proceeds_code"),
            GlClearingAccountCode = reader.ReadString(body, "gl_clearing_account_code"),
            IsDepreciable = reader.ReadBoolean(body, "is_depreciable"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new asset class.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateClassCommand> ClassAsync(JsonElement body, IValidator<CreateClassCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateClassCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            Criticality = reader.ReadString(body, "criticality"),
            DefaultMaintenanceIntervalDays = reader.ReadInt(body, "default_maintenance_interval_days"),
            RequiresCustodian = reader.ReadBoolean(body, "requires_custodian"),
            RequiresCalibration = reader.ReadBoolean(body, "requires_calibration"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new asset location.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateLocationCommand> LocationAsync(JsonElement body, IValidator<CreateLocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateLocationCommand
        {
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            LocationType = reader.ReadString(body, "location_type"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an asset location.</summary>
    /// <param name="id">The location.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateLocationCommand> LocationChangeAsync(Guid id, JsonElement body, IValidator<UpdateLocationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateLocationCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            ParentId = reader.ReadGuid(body, "parent_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            LocationType = reader.ReadString(body, "location_type"),
            Address = reader.ReadString(body, "address"),
            City = reader.ReadString(body, "city"),
            Country = reader.ReadString(body, "country"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the registration of an asset from a purchase document.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AcquireAssetCommand> AcquireAsync(JsonElement body, IValidator<AcquireAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AcquireAssetCommand
        {
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            CategoryId = reader.ReadGuid(body, "category_id"),
            Name = reader.ReadString(body, "name"),
            AssetClassId = reader.ReadGuid(body, "asset_class_id"),
            LocationId = reader.ReadGuid(body, "location_id"),
            CustodianUserId = reader.ReadGuid(body, "custodian_user_id"),
            CostCenterId = reader.ReadGuid(body, "cost_center_id"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            SalvageValue = reader.ReadDecimal(body, "salvage_value"),
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years"),
            WarrantyExpiryDate = reader.ReadDateOnly(body, "warranty_expiry_date"),
            Capitalize = reader.ReadBoolean(body, "capitalize"),
            CapitalizationDate = reader.ReadDateOnly(body, "capitalization_date"),
            InServiceDate = reader.ReadDateOnly(body, "in_service_date"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
            FiscalJurisdiction = reader.ReadString(body, "fiscal_jurisdiction"),
            FiscalRateId = reader.ReadGuid(body, "fiscal_rate_id"),
            FiscalSectorCode = reader.ReadString(body, "fiscal_sector_code"),
            IncentiveRegime = reader.ReadString(body, "incentive_regime"),
            IncentiveRatePercent = reader.ReadDecimal(body, "incentive_rate_percent"),
            IncentiveInstallmentYears = reader.ReadInt(body, "incentive_installment_years"),
            IncentiveInterconnectionDate = reader.ReadDateOnly(body, "incentive_interconnection_date"),
            ImmediateExpensingApplied = reader.ReadBoolean(body, "immediate_expensing_applied"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the change of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateAssetCommand> AssetChangeAsync(Guid id, JsonElement body, IValidator<UpdateAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateAssetCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            Description = reader.ReadString(body, "description"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            BarcodeTag = reader.ReadString(body, "barcode_tag"),
            Condition = reader.ReadString(body, "condition"),
            AssetClassId = reader.ReadGuid(body, "asset_class_id"),
            ReplacementCost = reader.ReadDecimal(body, "replacement_cost"),
            WarrantyExpiryDate = reader.ReadDateOnly(body, "warranty_expiry_date"),
            WarrantyProvider = reader.ReadString(body, "warranty_provider"),
            InsuranceProvider = reader.ReadString(body, "insurance_provider"),
            InsurancePolicyNumber = reader.ReadString(body, "insurance_policy_number"),
            InsuredValue = reader.ReadDecimal(body, "insured_value"),
            InsuranceExpiryDate = reader.ReadDateOnly(body, "insurance_expiry_date"),
            Specifications = reader.ReadObject(body, "specifications"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
