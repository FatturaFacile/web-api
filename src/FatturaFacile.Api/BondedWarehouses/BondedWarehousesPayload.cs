// <copyright file="BondedWarehousesPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.BondedWarehouses;
using FluentValidation;

namespace FatturaFacile.Api.BondedWarehouses;

/// <summary>
/// Reads the request bodies of the bonded warehouse endpoints, reporting wrong JSON types per field.
/// </summary>
public static class BondedWarehousesPayload
{
    /// <summary>Reads an authorization.</summary>
    /// <param name="id">The authorization to change; null to register.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveAuthorizationCommand> AuthorizationAsync(Guid? id, JsonElement body, IValidator<SaveAuthorizationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveAuthorizationCommand(
            id,
            reader.ReadGuid(body, "warehouse_id").Value,
            reader.ReadString(body, "authorization_code").Value,
            reader.ReadString(body, "customs_office_code").Value,
            reader.ReadString(body, "regime_type").Value,
            reader.ReadString(body, "warehouse_subtype").Value,
            reader.ReadString(body, "cgu_guarantee_reference").Value,
            reader.ReadDecimal(body, "cgu_max_ceiling_amount").Value,
            reader.ReadString(body, "currency").Value,
            reader.ReadString(body, "aeo_certificate_number").Value,
            reader.ReadString(body, "aeo_status").Value,
            reader.ReadDateOnly(body, "aeo_next_audit_date").Value,
            reader.ReadDateOnly(body, "valid_from").Value,
            reader.ReadDateOnly(body, "valid_to").Value,
            reader.ReadBoolean(body, "is_active").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads an entry of goods.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterMrnLotCommand> LotAsync(JsonElement body, IValidator<RegisterMrnLotCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterMrnLotCommand(new BondedMrnLotInput(
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadString(body, "mrn_number").Value,
            reader.ReadInt(body, "mrn_item_number").Value,
            reader.ReadString(body, "declaration_type").Value,
            reader.ReadDateOnly(body, "entry_date").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadGuid(body, "wms_lot_id").Value,
            reader.ReadString(body, "taric_hs_code").Value,
            reader.ReadString(body, "country_of_origin").Value,
            reader.ReadBoolean(body, "preferential_origin").Value,
            reader.ReadString(body, "preferential_agreement_code").Value,
            reader.ReadDecimal(body, "initial_quantity").Value,
            reader.ReadString(body, "unit_of_measure").Value,
            reader.ReadDecimal(body, "initial_net_weight_kg").Value,
            reader.ReadDecimal(body, "initial_gross_weight_kg").Value,
            reader.ReadDecimal(body, "customs_statistical_value").Value,
            reader.ReadDecimal(body, "duty_rate_percent").Value,
            reader.ReadDecimal(body, "vat_rate_percent").Value,
            reader.ReadDecimal(body, "suspended_duty_amount").Value,
            reader.ReadDecimal(body, "suspended_vat_amount").Value));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a discharge.</summary>
    /// <param name="simulate">Whether nothing is written.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<DischargeMrnLotsCommand> DischargeAsync(bool simulate, JsonElement body, IValidator<DischargeMrnLotsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var allocations = reader.ReadArray(body, "allocations").Value?
            .Select((row, index) =>
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"allocations.{index}.");
                return new DischargeAllocationInput(
                    reader.ReadGuid(row, "mrn_lot_id", prefix + "mrn_lot_id").Value,
                    reader.ReadDecimal(row, "quantity", prefix + "quantity").Value,
                    reader.ReadDecimal(row, "net_weight_kg", prefix + "net_weight_kg").Value);
            })
            .ToList();
        var command = new DischargeMrnLotsCommand(
            simulate,
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadString(body, "discharge_type").Value,
            reader.ReadString(body, "allocation_method").Value,
            reader.ReadDateOnly(body, "discharge_date").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadDecimal(body, "quantity").Value,
            allocations,
            reader.ReadString(body, "discharge_mrn_number").Value,
            reader.ReadString(body, "usual_handling_code").Value,
            reader.ReadString(body, "usual_handling_notes").Value,
            reader.ReadGuid(body, "customs_prospectus_document_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the confirmation of a proposal.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ConfirmMrnProposalCommand> ConfirmAsync(Guid id, JsonElement body, IValidator<ConfirmMrnProposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ConfirmMrnProposalCommand(id, new ProposalOverrides(
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadDecimal(body, "vat_rate_percent").Value,
            reader.ReadDecimal(body, "duty_rate_percent").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadDecimal(body, "quantity").Value,
            reader.ReadString(body, "unit_of_measure").Value,
            reader.ReadString(body, "country_of_origin").Value,
            reader.ReadGuid(body, "wms_lot_id").Value));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a rejection.</summary>
    /// <param name="id">The proposal.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RejectMrnProposalCommand> RejectAsync(Guid id, JsonElement body, IValidator<RejectMrnProposalCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RejectMrnProposalCommand(id, reader.ReadString(body, "reason").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the load payload of the IVA register.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<RegisterVatInboundCommand> VatInboundAsync(JsonElement body, IValidator<RegisterVatInboundCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RegisterVatInboundCommand(
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadString(body, "movement_type").Value,
            reader.ReadDateOnly(body, "movement_date").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadString(body, "lot_reference").Value,
            reader.ReadDecimal(body, "quantity").Value,
            reader.ReadDecimal(body, "base_goods_value").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the extraction preview payload.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<VatExtractionCommand> PreviewExtractionAsync(JsonElement body, IValidator<VatExtractionCommand> validator, CancellationToken cancellationToken) =>
        ExtractionAsync(preview: true, body, validator, cancellationToken);

    /// <summary>Reads the payload of an extraction to record.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<VatExtractionCommand> ExtractAsync(JsonElement body, IValidator<VatExtractionCommand> validator, CancellationToken cancellationToken) =>
        ExtractionAsync(preview: false, body, validator, cancellationToken);

    /// <summary>Reads the AEO reconciliation payload.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    public static Task<RunAeoReconciliationCommand> ReconciliationAsync(JsonElement body, IValidator<RunAeoReconciliationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var checks = reader.ReadArray(body, "partner_checks").Value?
            .Select((row, index) =>
            {
                var prefix = string.Create(CultureInfo.InvariantCulture, $"partner_checks.{index}.");
                return new PartnerCheckInput(
                    reader.ReadString(row, "partner_or_carrier_name", prefix + "partner_or_carrier_name").Value,
                    reader.ReadString(row, "partner_aeo_status", prefix + "partner_aeo_status").Value,
                    reader.ReadBoolean(row, "security_seal_verified", prefix + "security_seal_verified").Value,
                    reader.ReadString(row, "findings", prefix + "findings").Value,
                    reader.ReadString(row, "corrective_action", prefix + "corrective_action").Value);
            })
            .ToList();
        var command = new RunAeoReconciliationCommand(
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadDateOnly(body, "audit_date").Value,
            checks);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the extraction payload.</summary>
    /// <param name="preview">Whether nothing is written.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">A token to cancel the operation.</param>
    /// <returns>The command.</returns>
    private static Task<VatExtractionCommand> ExtractionAsync(bool preview, JsonElement body, IValidator<VatExtractionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new VatExtractionCommand(
            preview,
            reader.ReadGuid(body, "authorization_id").Value,
            reader.ReadString(body, "movement_type").Value,
            reader.ReadDateOnly(body, "movement_date").Value,
            reader.ReadGuid(body, "product_id").Value,
            reader.ReadString(body, "lot_reference").Value,
            reader.ReadDecimal(body, "quantity").Value,
            reader.ReadDecimal(body, "base_goods_value").Value,
            reader.ReadDecimal(body, "storage_and_processing_services_value").Value,
            reader.ReadDecimal(body, "vat_rate_percent").Value,
            reader.ReadString(body, "f24_payment_reference").Value,
            reader.ReadDateOnly(body, "f24_payment_date").Value,
            reader.ReadGuid(body, "declaration_of_intent_id").Value,
            reader.ReadGuid(body, "self_contact_id").Value,
            reader.ReadString(body, "notes").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }
}
