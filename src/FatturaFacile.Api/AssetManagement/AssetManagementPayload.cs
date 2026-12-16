// <copyright file="AssetManagementPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.AssetManagement.Allocations;
using FatturaFacile.Application.AssetManagement.Assets;
using FatturaFacile.Application.AssetManagement.Assignments;
using FatturaFacile.Application.AssetManagement.Books;
using FatturaFacile.Application.AssetManagement.Categories;
using FatturaFacile.Application.AssetManagement.Classes;
using FatturaFacile.Application.AssetManagement.Components;
using FatturaFacile.Application.AssetManagement.Custody;
using FatturaFacile.Application.AssetManagement.Lifecycle;
using FatturaFacile.Application.AssetManagement.Locations;
using FatturaFacile.Application.AssetManagement.Meters;
using FatturaFacile.Application.AssetManagement.Runs;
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

    /// <summary>Reads the capitalization of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CapitalizeAssetCommand> CapitalizeAsync(Guid id, JsonElement body, IValidator<CapitalizeAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CapitalizeAssetCommand
        {
            Id = id,
            CapitalizedCost = reader.ReadDecimal(body, "capitalized_cost"),
            SalvageValue = reader.ReadDecimal(body, "salvage_value"),
            CapitalizationDate = reader.ReadDateOnly(body, "capitalization_date"),
            InServiceDate = reader.ReadDateOnly(body, "in_service_date"),
            DepreciationStartDate = reader.ReadDateOnly(body, "depreciation_start_date"),
            DepreciationMethod = reader.ReadString(body, "depreciation_method"),
            ProRataConvention = reader.ReadString(body, "pro_rata_convention"),
            UsefulLifeYears = reader.ReadInt(body, "useful_life_years"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the commissioning of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CommissionAssetCommand> CommissionAsync(Guid id, JsonElement body, IValidator<CommissionAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CommissionAssetCommand { Id = id, CommissioningDate = reader.ReadDateOnly(body, "commissioning_date") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the transfer of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<TransferAssetCommand> TransferAsync(Guid id, JsonElement body, IValidator<TransferAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransferAssetCommand
        {
            Id = id,
            ToLocationId = reader.ReadGuid(body, "to_location_id"),
            ToCustodianId = reader.ReadGuid(body, "to_custodian_id"),
            ToProjectId = reader.ReadGuid(body, "to_project_id"),
            ToCostCenterId = reader.ReadGuid(body, "to_cost_center_id"),
            TransferDate = reader.ReadDateOnly(body, "transfer_date"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the improvement of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ImproveAssetCommand> ImproveAsync(Guid id, JsonElement body, IValidator<ImproveAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ImproveAssetCommand
        {
            Id = id,
            Amount = reader.ReadDecimal(body, "amount"),
            Description = reader.ReadString(body, "description"),
            ImprovementDate = reader.ReadDateOnly(body, "improvement_date"),
            SupplierId = reader.ReadGuid(body, "supplier_id"),
            PurchaseInvoiceId = reader.ReadGuid(body, "purchase_invoice_id"),
            PurchaseInvoiceNumber = reader.ReadString(body, "purchase_invoice_number"),
            ExtendsUsefulLifeMonths = reader.ReadInt(body, "extends_useful_life_months"),
            AffectsTaxBook = reader.ReadBoolean(body, "affects_tax_book"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the valuation of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ValuateAssetCommand> ValuateAsync(Guid id, JsonElement body, IValidator<ValuateAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ValuateAssetCommand
        {
            Id = id,
            ValuationType = reader.ReadString(body, "valuation_type"),
            FairValue = reader.ReadDecimal(body, "fair_value"),
            ValueInUse = reader.ReadDecimal(body, "value_in_use"),
            ValuationDate = reader.ReadDateOnly(body, "valuation_date"),
            AppraiserName = reader.ReadString(body, "appraiser_name"),
            Reason = reader.ReadString(body, "reason"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
            ApplyToTaxBook = reader.ReadBoolean(body, "apply_to_tax_book"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the reversal of the impairment of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ReverseImpairmentCommand> ReverseImpairmentAsync(Guid id, JsonElement body, IValidator<ReverseImpairmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReverseImpairmentCommand
        {
            Id = id,
            RecoverableAmount = reader.ReadDecimal(body, "recoverable_amount"),
            Reason = reader.ReadString(body, "reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the disposal of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<DisposeAssetCommand> DisposeAsync(Guid id, JsonElement body, IValidator<DisposeAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new DisposeAssetCommand
        {
            Id = id,
            DisposalType = reader.ReadString(body, "disposal_type"),
            DisposedPercentage = reader.ReadDecimal(body, "disposed_percentage"),
            ProceedsAmount = reader.ReadDecimal(body, "proceeds_amount"),
            DisposalCosts = reader.ReadDecimal(body, "disposal_costs"),
            DisposalDate = reader.ReadDateOnly(body, "disposal_date"),
            BuyerContactId = reader.ReadGuid(body, "buyer_contact_id"),
            SalesInvoiceId = reader.ReadGuid(body, "sales_invoice_id"),
            DisposalDocumentNumber = reader.ReadString(body, "disposal_document_number"),
            FiscalGainSpreadYears = reader.ReadInt(body, "fiscal_gain_spread_years"),
            Reason = reader.ReadString(body, "reason"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the preview of the disposal of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<PreviewDisposalQuery> PreviewDisposalAsync(Guid id, JsonElement body, IValidator<PreviewDisposalQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewDisposalQuery
        {
            Id = id,
            DisposalType = reader.ReadString(body, "disposal_type"),
            DisposedPercentage = reader.ReadDecimal(body, "disposed_percentage"),
            ProceedsAmount = reader.ReadDecimal(body, "proceeds_amount"),
            DisposalCosts = reader.ReadDecimal(body, "disposal_costs"),
            DisposalDate = reader.ReadDateOnly(body, "disposal_date"),
            BuyerContactId = reader.ReadGuid(body, "buyer_contact_id"),
            SalesInvoiceId = reader.ReadGuid(body, "sales_invoice_id"),
            DisposalDocumentNumber = reader.ReadString(body, "disposal_document_number"),
            FiscalGainSpreadYears = reader.ReadInt(body, "fiscal_gain_spread_years"),
            Reason = reader.ReadString(body, "reason"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the configuration of a parallel book of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="ledgerType">The ledger type of the route.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ConfigureAssetBookCommand> ConfigureBookAsync(Guid id, string ledgerType, JsonElement body, IValidator<ConfigureAssetBookCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfigureAssetBookCommand
        {
            Id = id,
            LedgerType = ledgerType,
            FiscalRegime = reader.ReadString(body, "fiscal_regime"),
            FiscalRateId = reader.ReadGuid(body, "fiscal_rate_id"),
            DepreciationMethod = reader.ReadString(body, "depreciation_method"),
            RatePercent = reader.ReadDecimal(body, "rate_percent"),
            UsefulLifeMonths = reader.ReadInt(body, "useful_life_months"),
            DecliningBalanceFactor = reader.ReadDecimal(body, "declining_balance_factor"),
            ProRataConvention = reader.ReadString(body, "pro_rata_convention"),
            SwitchToStraightLine = reader.ReadBoolean(body, "switch_to_straight_line"),
            ImmediateExpensing = reader.ReadBoolean(body, "immediate_expensing"),
            FirstYearHalfRate = reader.ReadBoolean(body, "first_year_half_rate"),
            ProMemoriaValue = reader.ReadDecimal(body, "pro_memoria_value"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new component of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AttachComponentCommand> ComponentAsync(Guid id, JsonElement body, IValidator<AttachComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AttachComponentCommand
        {
            Id = id,
            Name = reader.ReadString(body, "name"),
            ComponentCode = reader.ReadString(body, "component_code"),
            ComponentAssetId = reader.ReadGuid(body, "component_asset_id"),
            SerialNumber = reader.ReadString(body, "serial_number"),
            CostAllocation = reader.ReadDecimal(body, "cost_allocation"),
            UsefulLifeMonths = reader.ReadInt(body, "useful_life_months"),
            Condition = reader.ReadString(body, "condition"),
            InstalledDate = reader.ReadDateOnly(body, "installed_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the retirement of a component of an asset (the body is optional).</summary>
    /// <param name="id">The asset.</param>
    /// <param name="componentId">The component.</param>
    /// <param name="body">The body, if any.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RetireComponentCommand> RetireComponentAsync(Guid id, Guid componentId, JsonElement? body, IValidator<RetireComponentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RetireComponentCommand { Id = id, ComponentId = componentId, Status = reader.ReadString(body ?? default, "status") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the custody of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AssignCustodianCommand> CustodianAsync(Guid id, JsonElement body, IValidator<AssignCustodianCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignCustodianCommand
        {
            Id = id,
            CustodianUserId = reader.ReadGuid(body, "custodian_user_id"),
            Department = reader.ReadString(body, "department"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the assignment of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AssignAssetCommand> AssignmentAsync(Guid id, JsonElement body, IValidator<AssignAssetCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignAssetCommand
        {
            Id = id,
            AssigneeType = reader.ReadString(body, "assignee_type"),
            AssigneeId = reader.ReadGuid(body, "assignee_id"),
            AssigneeName = reader.ReadString(body, "assignee_name"),
            DepartmentId = reader.ReadGuid(body, "department_id"),
            ProjectId = reader.ReadGuid(body, "project_id"),
            LocationId = reader.ReadGuid(body, "location_id"),
            AssignedAt = reader.ReadDateOnly(body, "assigned_at"),
            ExpectedReturnAt = reader.ReadDateOnly(body, "expected_return_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the allocation of an asset to a project.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<AllocateAssetToProjectCommand> AllocationAsync(Guid id, JsonElement body, IValidator<AllocateAssetToProjectCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AllocateAssetToProjectCommand
        {
            Id = id,
            ProjectId = reader.ReadGuid(body, "project_id"),
            AllocatedFrom = reader.ReadDateOnly(body, "allocated_from"),
            AllocatedTo = reader.ReadDateOnly(body, "allocated_to"),
            HourlyRate = reader.ReadDecimal(body, "hourly_rate"),
            DailyRate = reader.ReadDecimal(body, "daily_rate"),
            UtilizedHours = reader.ReadDecimal(body, "utilized_hours"),
            UtilizedDays = reader.ReadDecimal(body, "utilized_days"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a meter reading of an asset.</summary>
    /// <param name="id">The asset.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RecordMeterReadingCommand> MeterReadingAsync(Guid id, JsonElement body, IValidator<RecordMeterReadingCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordMeterReadingCommand
        {
            Id = id,
            MeterCode = reader.ReadString(body, "meter_code"),
            ReadingValue = reader.ReadDecimal(body, "reading_value"),
            ReadAt = reader.ReadDate(body, "read_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a depreciation run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<ExecuteDepreciationRunCommand> RunAsync(JsonElement body, IValidator<ExecuteDepreciationRunCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExecuteDepreciationRunCommand
        {
            PeriodCode = reader.ReadString(body, "period_code"),
            PeriodType = reader.ReadString(body, "period_type"),
            LedgerType = reader.ReadString(body, "ledger_type"),
            SingleAssetId = reader.ReadGuid(body, "single_asset_id"),
            CategoryId = reader.ReadGuid(body, "category_id"),
            UnitsProducedByAssetId = reader.ReadDecimalMap(body, "units_produced_by_asset_id"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the simulation of a depreciation run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated query.</returns>
    public static Task<SimulateDepreciationQuery> SimulationAsync(JsonElement body, IValidator<SimulateDepreciationQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new SimulateDepreciationQuery
        {
            PeriodCode = reader.ReadString(body, "period_code"),
            PeriodType = reader.ReadString(body, "period_type"),
            LedgerType = reader.ReadString(body, "ledger_type"),
            SingleAssetId = reader.ReadGuid(body, "single_asset_id"),
            CategoryId = reader.ReadGuid(body, "category_id"),
            UnitsProducedByAssetId = reader.ReadDecimalMap(body, "units_produced_by_asset_id"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the year-end depreciation batch.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<YearEndBatchCommand> YearEndAsync(JsonElement body, IValidator<YearEndBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new YearEndBatchCommand
        {
            Year = reader.ReadInt(body, "year"),
            AutoPostToGl = reader.ReadBoolean(body, "auto_post_to_gl"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
