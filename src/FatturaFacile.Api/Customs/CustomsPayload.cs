// <copyright file="CustomsPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Customs;
using FatturaFacile.Application.Customs.TradeCompliance;
using FluentValidation;

namespace FatturaFacile.Api.Customs;

/// <summary>Reads the bodies of the requests of customs.</summary>
public static class CustomsPayload
{
    /// <summary>Reads the body of <see cref="SaveCustomsSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsSettingsCommand> SettingsAsync(JsonElement body, IValidator<SaveCustomsSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsSettingsCommand
        {
            Channel = reader.ReadString(body, "channel"),
            AutoRetrieve = reader.ReadBoolean(body, "auto_retrieve"),
            TraderIdentificationNumber = reader.ReadString(body, "trader_identification_number"),
            DeclarantNumber = reader.ReadInt(body, "declarant_number"),
            DeclarantName = reader.ReadString(body, "declarant_name"),
            DeclarantStreet = reader.ReadString(body, "declarant_street"),
            DeclarantPostalCode = reader.ReadString(body, "declarant_postal_code"),
            DeclarantCity = reader.ReadString(body, "declarant_city"),
            DeclarantCountry = reader.ReadString(body, "declarant_country"),
            CustomsAccount = reader.ReadString(body, "customs_account"),
            VatAccount = reader.ReadString(body, "vat_account"),
            VatNumber = reader.ReadString(body, "vat_number"),
            ReceiptRole = reader.ReadInt(body, "receipt_role"),
            DutyExpenseAccountId = reader.ReadGuid(body, "duty_expense_account_id"),
            CustomsPayableAccountId = reader.ReadGuid(body, "customs_payable_account_id"),
            ImportVatAccountId = reader.ReadGuid(body, "import_vat_account_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveCustomsMasterRecordCommand"/>.</summary>
    /// <param name="type">The code table.</param>
    /// <param name="id">The row to change; <see langword="null"/> to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsMasterRecordCommand> MasterRecordAsync(string type, Guid? id, JsonElement body, IValidator<SaveCustomsMasterRecordCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsMasterRecordCommand
        {
            DataType = type,
            Id = id,
            Code = reader.ReadString(body, "code"),
            TariffCode = reader.ReadString(body, "tariff_code"),
            NameDe = reader.ReadString(body, "name_de"),
            NameFr = reader.ReadString(body, "name_fr"),
            NameIt = reader.ReadString(body, "name_it"),
            NameEn = reader.ReadString(body, "name_en"),
            ValidFrom = reader.ReadDateOnly(body, "valid_from"),
            ValidTo = reader.ReadDateOnly(body, "valid_to"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateCustomsDeclarationFromDeliveryNoteCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateCustomsDeclarationFromDeliveryNoteCommand> FromDeliveryNoteAsync(JsonElement body, IValidator<CreateCustomsDeclarationFromDeliveryNoteCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateCustomsDeclarationFromDeliveryNoteCommand
        {
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            DeclarationType = reader.ReadString(body, "declaration_type"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveCustomsDeclarationCommand"/>.</summary>
    /// <param name="id">The declaration to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveCustomsDeclarationCommand> DeclarationAsync(Guid? id, JsonElement body, IValidator<SaveCustomsDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveCustomsDeclarationCommand
        {
            Id = id,
            DeclarationType = reader.ReadString(body, "declaration_type"),
            TraderDeclarationNumber = reader.ReadString(body, "trader_declaration_number"),
            TraderReference = reader.ReadString(body, "trader_reference"),
            DossierId = reader.ReadGuid(body, "dossier_id"),
            DeliveryNoteId = reader.ReadGuid(body, "delivery_note_id"),
            ConsignorContactId = reader.ReadGuid(body, "consignor_contact_id"),
            ConsigneeContactId = reader.ReadGuid(body, "consignee_contact_id"),
            ImporterContactId = reader.ReadGuid(body, "importer_contact_id"),
            ClearanceLocation = reader.ReadInt(body, "clearance_location"),
            DeclarationTime = reader.ReadInt(body, "declaration_time"),
            DeclarationKind = reader.ReadInt(body, "declaration_kind"),
            Language = reader.ReadString(body, "language"),
            CustomsOfficeNumber = reader.ReadString(body, "customs_office_number"),
            DispatchCountry = reader.ReadString(body, "dispatch_country"),
            DestinationCountry = reader.ReadString(body, "destination_country"),
            TransportMode = reader.ReadInt(body, "transport_mode"),
            TransportationType = reader.ReadInt(body, "transportation_type"),
            TransportationCountry = reader.ReadString(body, "transportation_country"),
            TransportationNumber = reader.ReadString(body, "transportation_number"),
            TransportInContainer = reader.ReadBoolean(body, "transport_in_container"),
            ContainerNumbers = reader.ReadStringList(body, "container_numbers"),
            Incoterms = reader.ReadString(body, "incoterms"),
            InvoiceCurrencyType = reader.ReadInt(body, "invoice_currency_type"),
            DeclaredOn = reader.ReadDateOnly(body, "declared_on"),
            CustomsRegime = reader.ReadString(body, "customs_regime"),
            TransitDocumentType = reader.ReadString(body, "transit_document_type"),
            TransitGuaranteeReference = reader.ReadString(body, "transit_guarantee_reference"),
            TransitDepartureOffice = reader.ReadString(body, "transit_departure_office"),
            TransitDestinationOffice = reader.ReadString(body, "transit_destination_office"),
            TransitDeadlineOn = reader.ReadDateOnly(body, "transit_deadline_on"),
            BorderCrossing = reader.ReadString(body, "border_crossing"),
            Items = reader.ReadArray(body, "items").Select((item, index) => Item(reader, item, index)),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="AssignCustomsMrnCommand"/>.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<AssignCustomsMrnCommand> MrnAsync(Guid id, JsonElement body, IValidator<AssignCustomsMrnCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new AssignCustomsMrnCommand { Id = id, Mrn = reader.ReadString(body, "mrn") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="LinkCustomsInvoicesCommand"/>.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<LinkCustomsInvoicesCommand> InvoicesAsync(Guid id, JsonElement body, IValidator<LinkCustomsInvoicesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var invoices = reader.ReadStringList(body, "invoice_ids");
        var command = new LinkCustomsInvoicesCommand
        {
            Id = id,
            InvoiceIds = invoices.Value?.Select(value => Guid.TryParse(value, out var parsed) ? parsed : (Guid?)null).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static CustomsDeclarationItemInput Item(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = string.Create(CultureInfo.InvariantCulture, $"items.{index}");
        var documents = reader.ReadArray(line, "produced_documents", key + ".produced_documents")
            .Select((document, position) => Document(reader, document, string.Create(CultureInfo.InvariantCulture, $"{key}.produced_documents.{position}")));
        return new CustomsDeclarationItemInput
        {
            ProductId = reader.ReadGuid(line, "product_id", key + ".product_id").Value,
            TraderItemId = reader.ReadString(line, "trader_item_id", key + ".trader_item_id").Value,
            Description = reader.ReadString(line, "description", key + ".description").Value,
            CommodityCode = reader.ReadString(line, "commodity_code", key + ".commodity_code").Value,
            StatisticalCode = reader.ReadInt(line, "statistical_code", key + ".statistical_code").Value,
            GrossMass = reader.ReadDecimal(line, "gross_mass", key + ".gross_mass").Value,
            NetMass = reader.ReadDecimal(line, "net_mass", key + ".net_mass").Value,
            AdditionalUnit = reader.ReadDecimal(line, "additional_unit", key + ".additional_unit").Value,
            PermitObligation = reader.ReadInt(line, "permit_obligation", key + ".permit_obligation").Value,
            NonCustomsLawObligation = reader.ReadInt(line, "non_customs_law_obligation", key + ".non_customs_law_obligation").Value,
            IsRepair = reader.ReadBoolean(line, "is_repair", key + ".is_repair").Value,
            CustomsClearanceType = reader.ReadInt(line, "customs_clearance_type", key + ".customs_clearance_type").Value,
            CommercialGood = reader.ReadInt(line, "commercial_good", key + ".commercial_good").Value,
            StatisticalValue = reader.ReadDecimal(line, "statistical_value", key + ".statistical_value").Value,
            VatValue = reader.ReadDecimal(line, "vat_value", key + ".vat_value").Value,
            VatCode = reader.ReadInt(line, "vat_code", key + ".vat_code").Value,
            DutyRate = reader.ReadDecimal(line, "duty_rate", key + ".duty_rate").Value,
            OriginCountry = reader.ReadString(line, "origin_country", key + ".origin_country").Value,
            Preference = reader.ReadBoolean(line, "preference", key + ".preference").Value,
            PackagingType = reader.ReadString(line, "packaging_type", key + ".packaging_type").Value,
            PackageQuantity = reader.ReadInt(line, "package_quantity", key + ".package_quantity").Value,
            PackagingReference = reader.ReadString(line, "packaging_reference", key + ".packaging_reference").Value,
            ProducedDocuments = documents.Value,
        };
    }

    private static CustomsProducedDocument Document(JsonFieldReader reader, JsonElement entry, string key) => new(
        reader.ReadString(entry, "document_type", key + ".document_type").Value,
        reader.ReadString(entry, "reference", key + ".reference").Value,
        reader.ReadString(entry, "issue_date", key + ".issue_date").Value);
}
