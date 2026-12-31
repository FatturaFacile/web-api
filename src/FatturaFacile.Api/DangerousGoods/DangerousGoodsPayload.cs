// <copyright file="DangerousGoodsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DangerousGoods;
using FatturaFacile.Application.Inventory.SafetySheets;
using FluentValidation;

namespace FatturaFacile.Api.DangerousGoods;

/// <summary>Reads the request bodies, forms and filters of the dangerous goods module.</summary>
public static class DangerousGoodsPayload
{
    private static readonly HashSet<string> FlagFields = new(["reach_compliant", "opchim_compliant", "is_extended_sds"], StringComparer.Ordinal);

    /// <summary>Reads a catalogue entry.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAdrUnCatalogEntryCommand> CatalogEntryAsync(Guid? id, JsonElement body, IValidator<SaveAdrUnCatalogEntryCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAdrUnCatalogEntryCommand
        {
            Id = id,
            UnNumber = reader.ReadString(body, "un_number"),
            ProperShippingNameIt = reader.ReadString(body, "proper_shipping_name_it"),
            ProperShippingNameDe = reader.ReadString(body, "proper_shipping_name_de"),
            ProperShippingNameFr = reader.ReadString(body, "proper_shipping_name_fr"),
            ProperShippingNameEn = reader.ReadString(body, "proper_shipping_name_en"),
            HazardClass = reader.ReadString(body, "hazard_class"),
            ClassificationCode = reader.ReadString(body, "classification_code"),
            PackingGroup = reader.ReadString(body, "packing_group"),
            Labels = reader.ReadStringList(body, "labels"),
            TunnelRestrictionCode = reader.ReadString(body, "tunnel_restriction_code"),
            TransportCategory = reader.ReadInt(body, "transport_category"),
            QuantityBasis = reader.ReadString(body, "quantity_basis"),
            LqMaxQuantity = reader.ReadDecimal(body, "lq_max_quantity"),
            LqUnit = reader.ReadString(body, "lq_unit"),
            EqCode = reader.ReadString(body, "eq_code"),
            SpecialProvisions = reader.ReadStringList(body, "special_provisions"),
            EnvironmentalHazard = reader.ReadBoolean(body, "environmental_hazard"),
            RequiresTechnicalName = reader.ReadBoolean(body, "requires_technical_name"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a driver certificate.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAdrDriverCommand> DriverAsync(Guid? id, JsonElement body, IValidator<SaveAdrDriverCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAdrDriverCommand
        {
            Id = id,
            EmployeeId = reader.ReadGuid(body, "employee_id"),
            DriverName = reader.ReadString(body, "driver_name"),
            CfpAdrNumber = reader.ReadString(body, "cfp_adr_number"),
            CfpAdrClasses = reader.ReadStringList(body, "cfp_adr_classes"),
            CfpAdrExpiryDate = reader.ReadDateOnly(body, "cfp_adr_expiry_date"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a vehicle profile.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAdrVehicleCommand> VehicleAsync(Guid? id, JsonElement body, IValidator<SaveAdrVehicleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAdrVehicleCommand
        {
            Id = id,
            FleetVehicleId = reader.ReadGuid(body, "fleet_vehicle_id"),
            LicensePlate = reader.ReadString(body, "license_plate"),
            HasOrangePlates = reader.ReadBoolean(body, "has_orange_plates"),
            HasAdrEquipmentKit = reader.ReadBoolean(body, "has_adr_equipment_kit"),
            AdrVehicleCertificateExpiry = reader.ReadDateOnly(body, "adr_vehicle_certificate_expiry"),
            TunnelPermitCategory = reader.ReadString(body, "tunnel_permit_category"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a dangerous profile.</summary>
    /// <param name="productId">The productId.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<SaveProductDangerousProfileCommand> ProfileAsync(Guid productId, JsonElement body, IValidator<SaveProductDangerousProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveProductDangerousProfileCommand
        {
            ProductId = productId,
            IsDangerousGood = reader.ReadBoolean(body, "is_dangerous_good"),
            AdrUnCatalogId = reader.ReadGuid(body, "adr_un_catalog_id"),
            CustomTechnicalNameIt = reader.ReadString(body, "custom_technical_name_it"),
            CustomTechnicalNameDe = reader.ReadString(body, "custom_technical_name_de"),
            CustomTechnicalNameFr = reader.ReadString(body, "custom_technical_name_fr"),
            CustomTechnicalNameEn = reader.ReadString(body, "custom_technical_name_en"),
            NetExplosiveMassKg = reader.ReadDecimal(body, "net_explosive_mass_kg"),
            DensityKgL = reader.ReadDecimal(body, "density_kg_l"),
            ContentPerUnit = reader.ReadDecimal(body, "content_per_unit"),
            ContentUnit = reader.ReadString(body, "content_unit"),
            IsLimitedQuantity = reader.ReadBoolean(body, "is_limited_quantity"),
            IsExceptedQuantity = reader.ReadBoolean(body, "is_excepted_quantity"),
            GhsPictograms = reader.ReadStringList(body, "ghs_pictograms"),
            SignalWord = reader.ReadString(body, "signal_word"),
            HazardStatements = reader.ReadStringList(body, "hazard_statements"),
            PrecautionaryStatements = reader.ReadStringList(body, "precautionary_statements"),
            UfiCode = reader.ReadString(body, "ufi_code"),
            SwissRpcSzid = reader.ReadString(body, "swiss_rpc_szid"),
            CasNumbers = reader.ReadStringList(body, "cas_numbers"),
            EcNumbers = reader.ReadStringList(body, "ec_numbers"),
            StorageClassTrgs510 = reader.ReadString(body, "storage_class_trgs510"),
            SuvaVkfNotes = reader.ReadString(body, "suva_vkf_notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a publication.</summary>
    /// <param name="id">The id.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<PublishSdsRevisionCommand> PublishAsync(Guid id, JsonElement body, IValidator<PublishSdsRevisionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PublishSdsRevisionCommand
        {
            RevisionId = id,
            Confirm = reader.ReadBoolean(body, "confirm").Value == true,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a manual send.</summary>
    /// <param name="body">The body.</param>
    /// <param name="idempotencyKey">The idempotencyKey.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellationToken.</param>
    /// <returns>The command.</returns>
    public static Task<ManualSdsSendCommand> ManualSendAsync(JsonElement body, string? idempotencyKey, IValidator<ManualSdsSendCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ManualSdsSendCommand
        {
            IdempotencyKey = idempotencyKey,
            CustomerId = reader.ReadGuid(body, "customer_id").Value,
            ProductId = reader.ReadGuid(body, "product_id").Value,
            RevisionId = reader.ReadGuid(body, "revision_id").Value,
            Language = reader.ReadString(body, "language").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a simulation.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SimulateAdrCommand> SimulationAsync(JsonElement body, IValidator<SimulateAdrCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items").Value ?? [];
        var command = new SimulateAdrCommand
        {
            Items = [.. items.Select((item, index) => Row(reader, item, string.Create(CultureInfo.InvariantCulture, $"items.{index}")))],
            DriverCertificateId = reader.ReadGuid(body, "driver_certificate_id").Value,
            VehicleProfileId = reader.ReadGuid(body, "vehicle_profile_id").Value,
            Date = reader.ReadDateOnly(body, "date").Value,
            Language = reader.ReadString(body, "language").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a transport assignment.</summary>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignAdrTransportCommand> AssignmentAsync(Guid noteId, JsonElement body, IValidator<AssignAdrTransportCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignAdrTransportCommand
        {
            DeliveryNoteId = noteId,
            DriverCertificateId = reader.ReadGuid(body, "driver_certificate_id").Value,
            VehicleProfileId = reader.ReadGuid(body, "vehicle_profile_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the multipart upload of a revision.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="file">The file.</param>
    /// <param name="form">The form.</param>
    /// <param name="idempotencyKey">The idempotency key.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UploadSdsRevisionCommand> RevisionAsync(Guid productId, SafetySheetFile? file, IFormCollection form, string? idempotencyKey, IValidator<UploadSdsRevisionCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(form);
        var fields = form.ToDictionary(
            f => f.Key,
            f => FlagFields.Contains(f.Key)
                ? JsonSerializer.SerializeToElement(IsSet(f.Value.ToString()))
                : JsonSerializer.SerializeToElement(f.Value.ToString()),
            StringComparer.Ordinal);
        var body = JsonSerializer.SerializeToElement(fields);
        var reader = new JsonFieldReader();
        var command = new UploadSdsRevisionCommand
        {
            ProductId = productId,
            File = file,
            IdempotencyKey = idempotencyKey,
            Language = reader.ReadString(body, "language"),
            VersionNumber = reader.ReadString(body, "version_number"),
            RevisionDate = reader.ReadDateOnly(body, "revision_date"),
            EffectiveDate = reader.ReadDateOnly(body, "effective_date"),
            ReachCompliant = reader.ReadBoolean(body, "reach_compliant"),
            OpchimCompliant = reader.ReadBoolean(body, "opchim_compliant"),
            IsExtendedSds = reader.ReadBoolean(body, "is_extended_sds"),
            ChangeSummary = reader.ReadString(body, "change_summary"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the requested document language.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The language, or none.</returns>
    public static string? Language(IQueryCollection query) => new QueryReader(query).ReadText("language");

    /// <summary>Reads the filters of the ledger.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static SdsLedgerFilter LedgerFilter(IQueryCollection query)
    {
        var reader = new QueryReader(query);
        return new SdsLedgerFilter(
            reader.ReadGuid("customer_id"),
            reader.ReadGuid("product_id"),
            reader.ReadText("status"),
            reader.ReadText("trigger"),
            reader.ReadDate("from"),
            reader.ReadDate("to"));
    }

    private static bool IsSet(string value) => string.Equals(value, "1", StringComparison.Ordinal) || string.Equals(value, "true", StringComparison.Ordinal);

    private static AdrLoadRow Row(JsonFieldReader reader, JsonElement item, string key) => new(
        Key: null,
        reader.ReadGuid(item, "product_id", key + ".product_id").Value ?? Guid.Empty,
        reader.ReadDecimal(item, "quantity", key + ".quantity").Value ?? -1m,
        reader.ReadString(item, "unit", key + ".unit").Value,
        reader.ReadString(item, "description", key + ".description").Value);
}
