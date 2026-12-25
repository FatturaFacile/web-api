// <copyright file="MultiBranchPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.MultiBranch;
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

    private static BranchAssignmentInput Assignment(JsonFieldReader reader, JsonElement item, int index)
    {
        var prefix = string.Create(CultureInfo.InvariantCulture, $"assignments.{index}.");
        return new BranchAssignmentInput(
            reader.ReadGuid(item, "branch_id", prefix + "branch_id").Value,
            reader.ReadBoolean(item, "is_default_branch", prefix + "is_default_branch").Value ?? false,
            reader.ReadBoolean(item, "can_view_all_branches", prefix + "can_view_all_branches").Value ?? false);
    }
}
