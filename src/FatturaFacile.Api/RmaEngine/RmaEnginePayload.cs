// <copyright file="RmaEnginePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RmaEngine.Authorizations;
using FatturaFacile.Application.RmaEngine.Inspection;
using FatturaFacile.Application.RmaEngine.Labels;
using FatturaFacile.Application.RmaEngine.Policies;
using FatturaFacile.Application.RmaEngine.Settlement;
using FluentValidation;

namespace FatturaFacile.Api.RmaEngine;

/// <summary>
/// Reads the JSON bodies of the RMA engine endpoints, reporting values of the wrong type with the validation errors.
/// </summary>
public static class RmaEnginePayload
{
    /// <summary>Reads the body of a return request.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateRmaAuthorizationCommand> NewAsync(JsonElement body, IValidator<CreateRmaAuthorizationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateRmaAuthorizationCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            ReturnChannel = reader.ReadString(body, "return_channel"),
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            Notes = reader.ReadString(body, "notes"),
            OverrideWindow = reader.ReadBoolean(body, "override_window"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) => ReadLine(reader, row, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the approval of a return.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ApproveRmaAuthorizationCommand> ApproveAsync(Guid id, JsonElement body, IValidator<ApproveRmaAuthorizationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ApproveRmaAuthorizationCommand
        {
            Id = id,
            Lines = reader.ReadArray(body, "lines").Select((row, index) =>
            {
                var prefix = Prefix(index);
                return new RmaApprovalLineInput
                {
                    LineId = reader.ReadGuid(row, "line_id", prefix + "line_id"),
                    ApprovedQty = reader.ReadDecimal(row, "approved_qty", prefix + "approved_qty"),
                };
            }),
            CarrierCode = reader.ReadString(body, "carrier_code"),
            GenerateLabel = reader.ReadBoolean(body, "generate_label"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            RejectionReason = reader.ReadString(body, "rejection_reason"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of the booking of a return label.</summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateRmaLabelCommand> LabelAsync(Guid id, JsonElement body, IValidator<GenerateRmaLabelCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateRmaLabelCommand { Id = id, CarrierCode = reader.ReadString(body, "carrier_code") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of a return policy.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpsertRmaPolicyCommand> PolicyAsync(JsonElement body, IValidator<UpsertRmaPolicyCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpsertRmaPolicyCommand
        {
            LegalEntityId = reader.ReadGuid(body, "legal_entity_id"),
            FiscalCountry = reader.ReadString(body, "fiscal_country"),
            ReturnWindowDays = reader.ReadInt(body, "return_window_days"),
            WarrantyMonths = reader.ReadInt(body, "warranty_months"),
            RestockingFeePercent = reader.ReadDecimal(body, "restocking_fee_percent"),
            DefaultCarrierCode = reader.ReadString(body, "default_carrier_code"),
            RequireLotMatch = reader.ReadBoolean(body, "require_lot_match"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a receipt or inspection.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ReceiveInspectRmaCommand> ReceiveInspectAsync(Guid id, JsonElement body, IValidator<ReceiveInspectRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ReceiveInspectRmaCommand
        {
            Id = id,
            Source = reader.ReadString(body, "source"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Lines = reader.ReadArray(body, "lines").Select((row, index) =>
            {
                var prefix = Prefix(index);
                return new RmaInspectionLineInput
                {
                    LineId = reader.ReadGuid(row, "line_id", prefix + "line_id"),
                    ReceivedQty = reader.ReadDecimal(row, "received_qty", prefix + "received_qty"),
                    Disposition = reader.ReadString(row, "disposition", prefix + "disposition"),
                    SupplierId = reader.ReadGuid(row, "supplier_id", prefix + "supplier_id"),
                    WarehouseId = reader.ReadGuid(row, "warehouse_id", prefix + "warehouse_id"),
                    Notes = reader.ReadString(row, "notes", prefix + "notes"),
                    Photos = ReadPhotos(reader, row, "photos", prefix + "photos"),
                };
            }),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a settlement preview.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<PreviewRmaSettlementQuery> PreviewAsync(Guid id, JsonElement body, IValidator<PreviewRmaSettlementQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new PreviewRmaSettlementQuery { Id = id, Resolutions = ReadResolutions(reader, body) };
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>
    /// Reads the body of a settlement.
    /// </summary>
    /// <param name="id">The return.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SettleRmaCommand> SettleAsync(Guid id, JsonElement body, IValidator<SettleRmaCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SettleRmaCommand
        {
            Id = id,
            Resolutions = ReadResolutions(reader, body),
            IssueCreditNoteNow = reader.ReadBoolean(body, "issue_credit_note_now"),
            RefundMethod = reader.ReadString(body, "refund_method"),
            RefundIban = reader.ReadString(body, "refund_iban"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<RmaSettlementLineInput>?> ReadResolutions(JsonFieldReader reader, JsonElement body) =>
        reader.ReadArray(body, "resolutions").Select((row, index) =>
        {
            var prefix = "resolutions." + index.ToString(CultureInfo.InvariantCulture) + ".";
            return new RmaSettlementLineInput
            {
                LineId = reader.ReadGuid(row, "line_id", prefix + "line_id"),
                FinancialResolution = reader.ReadString(row, "financial_resolution", prefix + "financial_resolution"),
                RestockingFeePercent = reader.ReadDecimal(row, "restocking_fee_percent", prefix + "restocking_fee_percent"),
                ReplacementProductId = reader.ReadGuid(row, "replacement_product_id", prefix + "replacement_product_id"),
            };
        });

    private static Optional<IReadOnlyList<RmaPhotoInput>?> ReadPhotos(JsonFieldReader reader, JsonElement row, string name, string errorKey) =>
        reader.ReadArray(row, name, errorKey).Select((photo, photoIndex) =>
        {
            var photoPrefix = errorKey + "." + photoIndex.ToString(CultureInfo.InvariantCulture) + ".";
            return new RmaPhotoInput
            {
                Path = reader.ReadString(photo, "path", photoPrefix + "path"),
                Name = reader.ReadString(photo, "name", photoPrefix + "name"),
                Kind = reader.ReadString(photo, "kind", photoPrefix + "kind"),
            };
        });

    private static string Prefix(int index) => "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";

    private static RmaAuthorizationLineInput ReadLine(JsonFieldReader reader, JsonElement row, int index)
    {
        var prefix = Prefix(index);
        return new RmaAuthorizationLineInput
        {
            SourceLineId = reader.ReadGuid(row, "source_line_id", prefix + "source_line_id"),
            RequestedQty = reader.ReadDecimal(row, "requested_qty", prefix + "requested_qty"),
            ReturnReasonCode = reader.ReadString(row, "return_reason_code", prefix + "return_reason_code"),
            LotNumber = reader.ReadString(row, "lot_number", prefix + "lot_number"),
            SerialNumber = reader.ReadString(row, "serial_number", prefix + "serial_number"),
            PhotoAttachments = reader.ReadArray(row, "photo_attachments", prefix + "photo_attachments").Select((photo, photoIndex) =>
            {
                var photoPrefix = prefix + "photo_attachments." + photoIndex.ToString(CultureInfo.InvariantCulture) + ".";
                return new RmaPhotoInput
                {
                    Path = reader.ReadString(photo, "path", photoPrefix + "path"),
                    Name = reader.ReadString(photo, "name", photoPrefix + "name"),
                    Kind = reader.ReadString(photo, "kind", photoPrefix + "kind"),
                };
            }),
        };
    }
}
