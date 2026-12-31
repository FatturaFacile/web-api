// <copyright file="MultiBranchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.MultiBranch;
using FatturaFacile.Domain.MultiBranch;
using FluentValidation;

namespace FatturaFacile.Api.MultiBranch;

/// <summary>Reads the bodies of the requests of the multi-branch module.</summary>
public static class MultiBranchPayload
{
    /// <summary>Reads the body of <see cref="SaveBranchCommand"/>.</summary>
    /// <param name="id">The branch to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBranchCommand> BranchAsync(Guid? id, JsonElement body, IValidator<SaveBranchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveBranchCommand
        {
            Id = id,
            BranchCode = reader.ReadString(body, "branch_code"),
            Name = reader.ReadString(body, "name"),
            BranchType = reader.ReadString(body, "branch_type"),
            BurReeEstablishmentId = reader.ReadString(body, "bur_ree_establishment_id"),
            ZefixBranchUid = reader.ReadString(body, "zefix_branch_uid"),
            CantonCode = reader.ReadString(body, "canton_code"),
            DefaultLanguage = reader.ReadString(body, "default_language"),
            QrIban = reader.ReadString(body, "qr_iban"),
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            ReaOfficeProvince = reader.ReadString(body, "rea_office_province"),
            ReaLocalUnitNumber = reader.ReadString(body, "rea_local_unit_number"),
            SeparateVatActivityArt36Id = reader.ReadGuid(body, "separate_vat_activity_art36_id"),
            DefaultWarehouseId = reader.ReadGuid(body, "default_warehouse_id"),
            DefaultBankAccountId = reader.ReadGuid(body, "default_bank_account_id"),
            DefaultGeoPriceListId = reader.ReadGuid(body, "default_geo_price_list_id"),
            AddressStreet = reader.ReadString(body, "address_street"),
            AddressCity = reader.ReadString(body, "address_city"),
            AddressPostalCode = reader.ReadString(body, "address_postal_code"),
            AddressCountry = reader.ReadString(body, "address_country"),
            LetterheadHeaderHtml = reader.ReadString(body, "letterhead_header_html"),
            LetterheadFooterHtml = reader.ReadString(body, "letterhead_footer_html"),
            LogoMediaId = reader.ReadGuid(body, "logo_media_id"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            IsHeadquarters = reader.ReadBoolean(body, "is_headquarters"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveVatActivityCommand"/>.</summary>
    /// <param name="id">The activity to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveVatActivityCommand> ActivityAsync(Guid? id, JsonElement body, IValidator<SaveVatActivityCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveVatActivityCommand
        {
            Id = id,
            ActivityCode = reader.ReadString(body, "activity_code"),
            AtecoCode = reader.ReadString(body, "ateco_code"),
            Description = reader.ReadString(body, "description"),
            RegimeType = reader.ReadString(body, "regime_type"),
            ProRataDeductionPct = reader.ReadDecimal(body, "pro_rata_deduction_pct"),
            IsMainActivity = reader.ReadBoolean(body, "is_main_activity"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveBranchAssignmentsCommand"/>.</summary>
    /// <param name="userId">The user.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveBranchAssignmentsCommand> AssignmentsAsync(Guid userId, JsonElement body, IValidator<SaveBranchAssignmentsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "assignments").Value;
        var command = new SaveBranchAssignmentsCommand(userId, items is null ? null : [.. items.Select((item, index) => Assignment(reader, item, index))]);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveSequenceCommand"/>.</summary>
    /// <param name="id">The sequence to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSequenceCommand> SequenceAsync(Guid? id, JsonElement body, IValidator<SaveSequenceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSequenceCommand
        {
            Id = id,
            BranchId = reader.ReadGuid(body, "branch_id"),
            SeparateVatActivityArt36Id = reader.ReadGuid(body, "separate_vat_activity_art36_id"),
            DocumentType = reader.ReadString(body, "document_type"),
            FiscalYear = reader.ReadInt(body, "fiscal_year"),
            PrefixPattern = reader.ReadString(body, "prefix_pattern"),
            PaddingLength = reader.ReadInt(body, "padding_length"),
            StrictChronologicalLock = reader.ReadBoolean(body, "strict_chronological_lock"),
            SdiSeriesCode = reader.ReadString(body, "sdi_series_code"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PreviewSequenceQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewSequenceQuery> PreviewAsync(JsonElement body, IValidator<PreviewSequenceQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewSequenceQuery
        {
            BranchId = reader.ReadGuid(body, "branch_id").Value,
            SeparateVatActivityArt36Id = reader.ReadGuid(body, "separate_vat_activity_art36_id").Value,
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            PrefixPattern = reader.ReadString(body, "prefix_pattern").Value,
            PaddingLength = reader.ReadInt(body, "padding_length").Value,
            CurrentLastNumber = reader.ReadInt(body, "current_last_number").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AllocateNumberCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AllocateNumberCommand> AllocationAsync(JsonElement body, IValidator<AllocateNumberCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AllocateNumberCommand
        {
            SequenceId = reader.ReadGuid(body, "sequence_id").Value,
            BranchId = reader.ReadGuid(body, "branch_id").Value,
            DocumentType = reader.ReadString(body, "document_type").Value,
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            SeparateVatActivityArt36Id = reader.ReadGuid(body, "separate_vat_activity_art36_id").Value,
            DocumentDate = reader.ReadDateOnly(body, "document_date").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="IssueInternalTransferCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<IssueInternalTransferCommand> TransferAsync(JsonElement body, IValidator<IssueInternalTransferCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new IssueInternalTransferCommand
        {
            FromActivityId = reader.ReadGuid(body, "from_activity_id").Value,
            ToActivityId = reader.ReadGuid(body, "to_activity_id").Value,
            TransferDate = reader.ReadDateOnly(body, "transfer_date").Value,
            TaxableAmount = reader.ReadDecimal(body, "taxable_amount").Value,
            VatRate = reader.ReadDecimal(body, "vat_rate").Value,
            Description = reader.ReadString(body, "description").Value,
            BranchId = reader.ReadGuid(body, "branch_id").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveGeoPriceListCommand"/>.</summary>
    /// <param name="id">The list to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveGeoPriceListCommand> GeoPriceListAsync(Guid? id, JsonElement body, IValidator<SaveGeoPriceListCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveGeoPriceListCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code"),
            Name = reader.ReadString(body, "name"),
            CurrencyCode = reader.ReadString(body, "currency_code"),
            BasePriceListId = reader.ReadGuid(body, "base_price_list_id"),
            Zones = Zones(reader, body),
            RegionalMarkupOrDiscountPct = reader.ReadDecimal(body, "regional_markup_or_discount_pct"),
            TransportZoneSurchargeType = reader.ReadString(body, "transport_zone_surcharge_type"),
            TransportZoneSurchargeValue = reader.ReadDecimal(body, "transport_zone_surcharge_value"),
            TransportZoneWeightTiers = Tiers(reader, body),
            Priority = reader.ReadInt(body, "priority"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Overrides = Overrides(reader, body),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SyncGeoPriceOverridesCommand"/>.</summary>
    /// <param name="id">The list.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SyncGeoPriceOverridesCommand> GeoOverridesAsync(Guid id, JsonElement body, IValidator<SyncGeoPriceOverridesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SyncGeoPriceOverridesCommand(id, Overrides(reader, body).Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ResolveGeoPriceQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ResolveGeoPriceQuery> ResolvePriceAsync(JsonElement body, IValidator<ResolveGeoPriceQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ResolveGeoPriceQuery
        {
            ProductId = reader.ReadGuid(body, "product_id").Value,
            Quantity = reader.ReadDecimal(body, "quantity").Value,
            Date = reader.ReadDateOnly(body, "date").Value,
            Country = reader.ReadString(body, "country").Value,
            Canton = reader.ReadString(body, "canton").Value,
            Region = reader.ReadString(body, "region").Value,
            Province = reader.ReadString(body, "province").Value,
            BranchId = reader.ReadGuid(body, "branch_id").Value,
            Currency = reader.ReadString(body, "currency").Value,
            WeightKg = reader.ReadDecimal(body, "weight_kg").Value,
            PriceListId = reader.ReadGuid(body, "price_list_id").Value,
        };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    private static Optional<GeoZones?> Zones(JsonFieldReader reader, JsonElement body)
    {
        var sent = reader.ReadStructure(body, "region_canton_or_branch_list");
        return !sent.HasValue ? default : new Optional<GeoZones?>(Parse(reader, sent.Value));
    }

    private static GeoZones? Parse(JsonFieldReader reader, JsonElement? value) =>
        value is { ValueKind: JsonValueKind.Object } zones
            ? new GeoZones(
                Codes(reader, zones, "countries"),
                Codes(reader, zones, "cantons"),
                Codes(reader, zones, "regions"),
                Codes(reader, zones, "provinces"),
                Codes(reader, zones, "branch_ids"))
            : null;

    private static IReadOnlyList<string> Codes(JsonFieldReader reader, JsonElement zones, string name)
    {
        var items = reader.ReadArray(zones, name, "region_canton_or_branch_list." + name).Value ?? [];
        return [.. items.Select(static item => item.ValueKind == JsonValueKind.String ? item.GetString()!.Trim() : item.GetRawText())];
    }

    private static Optional<IReadOnlyList<GeoWeightTierInput>?> Tiers(JsonFieldReader reader, JsonElement body)
    {
        var sent = reader.ReadArray(body, "transport_zone_weight_tiers");
        return sent.HasValue
            ? new Optional<IReadOnlyList<GeoWeightTierInput>?>(sent.Value?.Select((item, index) =>
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"transport_zone_weight_tiers.{index}.");
                return new GeoWeightTierInput(
                    reader.ReadDecimal(item, "up_to_kg", prefix + "up_to_kg").Value,
                    reader.ReadDecimal(item, "amount", prefix + "amount").Value);
            }).ToList())
            : default;
    }

    private static Optional<IReadOnlyList<GeoPriceOverrideInput>?> Overrides(JsonFieldReader reader, JsonElement body)
    {
        var sent = reader.ReadArray(body, "overrides");
        return sent.HasValue
            ? new Optional<IReadOnlyList<GeoPriceOverrideInput>?>(sent.Value?.Select((item, index) =>
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"overrides.{index}.");
                return new GeoPriceOverrideInput(
                    reader.ReadGuid(item, "product_id", prefix + "product_id").Value,
                    reader.ReadDecimal(item, "override_unit_price", prefix + "override_unit_price").Value,
                    reader.ReadDecimal(item, "min_quantity", prefix + "min_quantity").Value);
            }).ToList())
            : default;
    }

    private static BranchAssignmentInput Assignment(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"assignments.{index}.");
        return new BranchAssignmentInput(
            reader.ReadGuid(item, "branch_id", prefix + "branch_id").Value,
            reader.ReadBoolean(item, "is_default_branch", prefix + "is_default_branch").Value ?? false,
            reader.ReadBoolean(item, "can_view_all_branches", prefix + "can_view_all_branches").Value ?? false);
    }
}
