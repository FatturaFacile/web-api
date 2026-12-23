// <copyright file="EsterometroPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Esterometro;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.Esterometro;

/// <summary>Reads the bodies of the requests of the esterometro module.</summary>
public static class EsterometroPayload
{
    /// <summary>Reads the body of <see cref="ClassifyPreviewQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<ClassifyPreviewQuery> ClassifyAsync(JsonElement body, IValidator<ClassifyPreviewQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var query = new ClassifyPreviewQuery(
            reader.ReadGuid(body, "passive_invoice_id").Value,
            reader.ReadString(body, "supplier_country_code").Value,
            reader.ReadString(body, "transaction_nature").Value,
            reader.ReadString(body, "source_vat_nature").Value,
            reader.ReadBoolean(body, "has_customs_import_bill").Value ?? false,
            reader.ReadBoolean(body, "supplier_charged_italian_vat").Value ?? false,
            reader.ReadString(body, "regularization_trigger").Value,
            reader.ReadString(body, "override_document_type").Value);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveSelfInvoiceRuleCommand"/>.</summary>
    /// <param name="id">The rule to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSelfInvoiceRuleCommand> RuleAsync(Guid? id, JsonElement body, IValidator<SaveSelfInvoiceRuleCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSelfInvoiceRuleCommand
        {
            Id = id,
            Code = reader.ReadString(body, "code").Value,
            Name = reader.ReadString(body, "name").Value,
            DocumentType = reader.ReadString(body, "document_type").Value,
            SupplierRegion = reader.ReadString(body, "supplier_region").Value,
            SupplierCountryCode = reader.ReadString(body, "supplier_country_code"),
            TransactionNature = reader.ReadString(body, "transaction_nature").Value,
            SourceVatNaturePrefix = reader.ReadString(body, "source_vat_nature_prefix"),
            DefaultVatRate = reader.ReadDecimal(body, "default_vat_rate").Value,
            DefaultVatNature = reader.ReadString(body, "default_vat_nature"),
            DefaultDeductibilityPercent = reader.ReadDecimal(body, "default_deductibility_percent").Value,
            SoggettoEmittente = reader.ReadString(body, "soggetto_emittente"),
            Priority = reader.ReadInt(body, "priority"),
            LegalReference = reader.ReadString(body, "legal_reference"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreateSelfInvoiceCommand"/>.</summary>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSelfInvoiceCommand> CreateAsync(bool includeXml, JsonElement body, IValidator<CreateSelfInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSelfInvoiceCommand
        {
            PassiveInvoiceId = reader.ReadGuid(body, "passive_invoice_id").Value,
            SupplierId = reader.ReadGuid(body, "supplier_id").Value,
            DocumentType = reader.ReadString(body, "document_type").Value,
            TransactionNature = reader.ReadString(body, "transaction_nature").Value,
            OverrideReason = reader.ReadString(body, "override_reason").Value,
            RegularizationTrigger = reader.ReadString(body, "regularization_trigger").Value,
            IntegrationDate = reader.ReadDateOnly(body, "integration_date").Value,
            OperationDate = reader.ReadDateOnly(body, "operation_date").Value,
            ReceiptDate = reader.ReadDateOnly(body, "receipt_date").Value,
            SupplierCountryCode = reader.ReadString(body, "supplier_country_code").Value,
            SupplierName = reader.ReadString(body, "supplier_name").Value,
            SupplierVatNumber = reader.ReadString(body, "supplier_vat_number").Value,
            SupplierFiscalCode = reader.ReadString(body, "supplier_fiscal_code").Value,
            SupplierAddress = Address(reader, reader.ReadStructure(body, "supplier_address")),
            OriginalInvoiceNumber = reader.ReadString(body, "original_invoice_number").Value,
            OriginalInvoiceDate = reader.ReadDateOnly(body, "original_invoice_date").Value,
            OriginalSdiIdentifier = reader.ReadString(body, "original_sdi_identifier").Value,
            OriginalCurrency = reader.ReadString(body, "original_currency").Value,
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate").Value,
            Notes = reader.ReadString(body, "notes").Value,
            ValidateAndReconcile = reader.ReadBoolean(body, "validate_and_reconcile").Value ?? false,
            IncludeXml = includeXml,
            Lines = reader.ReadArray(body, "lines").Value?.Select((item, index) => Line(reader, item, index)).ToList(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of <see cref="GenerateSelfInvoiceFromPassiveCommand"/>.</summary>
    /// <param name="passiveInvoiceId">The passive invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateSelfInvoiceFromPassiveCommand> FromPassiveAsync(Guid passiveInvoiceId, bool includeXml, JsonElement body, IValidator<GenerateSelfInvoiceFromPassiveCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateSelfInvoiceFromPassiveCommand(passiveInvoiceId)
        {
            DocumentType = reader.ReadString(body, "document_type").Value,
            TransactionNature = reader.ReadString(body, "transaction_nature").Value,
            RegularizationTrigger = reader.ReadString(body, "regularization_trigger").Value,
            IntegrationDate = reader.ReadDateOnly(body, "integration_date").Value,
            ExchangeRate = reader.ReadDecimal(body, "exchange_rate").Value,
            VatRate = reader.ReadDecimal(body, "vat_rate").Value,
            DeductibilityPercent = reader.ReadDecimal(body, "deductibility_percent").Value,
            OverrideReason = reader.ReadString(body, "override_reason").Value,
            Notes = reader.ReadString(body, "notes").Value,
            ValidateAndReconcile = reader.ReadBoolean(body, "validate_and_reconcile").Value ?? false,
            IncludeXml = includeXml || (reader.ReadBoolean(body, "include_xml").Value ?? false),
            AllowDuplicate = reader.ReadBoolean(body, "allow_duplicate").Value ?? false,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="BatchSendSelfInvoicesCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<BatchSendSelfInvoicesCommand> BatchSendAsync(JsonElement body, IValidator<BatchSendSelfInvoicesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new BatchSendSelfInvoicesCommand(reader.ReadStringList(body, "ids").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="UpdateSelfInvoiceCommand"/>.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<UpdateSelfInvoiceCommand> UpdateAsync(Guid id, bool includeXml, JsonElement body, IValidator<UpdateSelfInvoiceCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var rawAddress = reader.ReadStructure(body, "supplier_address");
        var command = new UpdateSelfInvoiceCommand
        {
            Id = id,
            IncludeXml = includeXml,
            DocumentType = reader.ReadString(body, "document_type"),
            OverrideReason = reader.ReadString(body, "override_reason"),
            SupplierName = reader.ReadString(body, "supplier_name"),
            SupplierVatNumber = reader.ReadString(body, "supplier_vat_number"),
            SupplierFiscalCode = reader.ReadString(body, "supplier_fiscal_code"),
            SupplierCountryCode = reader.ReadString(body, "supplier_country_code"),
            SupplierAddress = rawAddress.HasValue ? new Optional<SupplierAddressDto?>(Address(reader, rawAddress)) : default,
            OriginalInvoiceNumber = reader.ReadString(body, "original_invoice_number"),
            OriginalInvoiceDate = reader.ReadDateOnly(body, "original_invoice_date"),
            OriginalSdiIdentifier = reader.ReadString(body, "original_sdi_identifier"),
            RecipientCode = reader.ReadString(body, "recipient_code"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="RecordSdiNotificationCommand"/>.</summary>
    /// <param name="id">The self-invoice.</param>
    /// <param name="includeXml">Whether the response carries the file.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RecordSdiNotificationCommand> NotificationAsync(Guid id, bool includeXml, JsonElement body, IValidator<RecordSdiNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordSdiNotificationCommand
        {
            Id = id,
            IncludeXml = includeXml,
            NotificationType = reader.ReadString(body, "notification_type").Value,
            SdiIdentificativo = reader.ReadString(body, "sdi_identificativo").Value,
            ErrorCode = reader.ReadString(body, "error_code").Value,
            ErrorDescription = reader.ReadString(body, "error_description").Value,
            RawPayload = reader.ReadString(body, "raw_payload").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveSelfInvoiceSettingsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveSelfInvoiceSettingsCommand> SettingsAsync(JsonElement body, IValidator<SaveSelfInvoiceSettingsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveSelfInvoiceSettingsCommand
        {
            AutoGenerateMode = reader.ReadString(body, "auto_generate_mode"),
            AutoPostVatRegisters = reader.ReadBoolean(body, "auto_post_vat_registers"),
            AutoPostJournal = reader.ReadBoolean(body, "auto_post_journal"),
            SalesVatSectionCode = reader.ReadString(body, "sales_vat_section_code"),
            PurchaseVatSectionCode = reader.ReadString(body, "purchase_vat_section_code"),
            NumberingPrefix = reader.ReadString(body, "numbering_prefix"),
            NumberingPadding = reader.ReadInt(body, "numbering_padding"),
            DefaultRecipientCode = reader.ReadString(body, "default_recipient_code"),
            UseTenantSdiCode = reader.ReadBoolean(body, "use_tenant_sdi_code"),
            SignatureFormat = reader.ReadString(body, "signature_format"),
            ClearingAccountId = reader.ReadGuid(body, "clearing_account_id"),
            NonDeductibleAccountId = reader.ReadGuid(body, "non_deductible_account_id"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static SupplierAddressDto? Address(JsonFieldReader reader, Optional<JsonElement?> structure)
    {
        var raw = structure.Value;
        var address = raw is { ValueKind: JsonValueKind.Object } element ? element : default(JsonElement?);
        return address is null
            ? null
            : new SupplierAddressDto(
                reader.ReadString(address.Value, "street", "supplier_address.street").Value,
                reader.ReadString(address.Value, "postal_code", "supplier_address.postal_code").Value,
                reader.ReadString(address.Value, "city", "supplier_address.city").Value,
                reader.ReadString(address.Value, "province", "supplier_address.province").Value);
    }

    private static SelfInvoiceLineInput Line(JsonFieldReader reader, JsonElement item, int index)
    {
        string Key(string field) => string.Create(CultureInfo.InvariantCulture, $"lines.{index}.{field}");
        return new SelfInvoiceLineInput
        {
            Description = reader.ReadString(item, "description", Key("description")).Value,
            TransactionNature = reader.ReadString(item, "transaction_nature", Key("transaction_nature")).Value,
            Quantity = reader.ReadDecimal(item, "quantity", Key("quantity")).Value,
            UnitPriceOriginal = reader.ReadDecimal(item, "unit_price_original", Key("unit_price_original")).Value,
            TaxableAmountOriginal = reader.ReadDecimal(item, "taxable_amount_original", Key("taxable_amount_original")).Value,
            VatRate = reader.ReadDecimal(item, "vat_rate", Key("vat_rate")).Value,
            VatNature = reader.ReadString(item, "vat_nature", Key("vat_nature")).Value,
            DeductibilityPercent = reader.ReadDecimal(item, "deductibility_percent", Key("deductibility_percent")).Value,
            NormativeReference = reader.ReadString(item, "normative_reference", Key("normative_reference")).Value,
        };
    }
}
