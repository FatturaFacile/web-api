// <copyright file="IntrastatPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Intrastat;
using FluentValidation;

namespace FatturaFacile.Api.Intrastat;

/// <summary>Reads the bodies of the requests of INTRASTAT.</summary>
public static class IntrastatPayload
{
    /// <summary>Reads the body of <see cref="SaveIntrastatDeclarationCommand"/>.</summary>
    /// <param name="id">The declaration to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveIntrastatDeclarationCommand> DeclarationAsync(Guid? id, JsonElement body, IValidator<SaveIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveIntrastatDeclarationCommand
        {
            Id = id,
            Flow = reader.ReadString(body, "flow"),
            Year = reader.ReadInt(body, "year"),
            Periodicity = reader.ReadString(body, "periodicity"),
            Period = reader.ReadInt(body, "period"),
            ReferenceNumber = reader.ReadInt(body, "reference_number"),
            ContentCode = reader.ReadInt(body, "content_code"),
            SpecialCaseCode = reader.ReadInt(body, "special_case_code"),
            ObligatedVatNumber = reader.ReadString(body, "obligated_vat_number"),
            DelegateVatNumber = reader.ReadString(body, "delegate_vat_number"),
            IncludesStatisticalData = reader.ReadBoolean(body, "includes_statistical_data"),
            HasAnnualFlowsAbove20Million = reader.ReadBoolean(body, "has_annual_flows_above_20_million"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="GenerateIntrastatDeclarationCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateIntrastatDeclarationCommand> GenerateAsync(JsonElement body, IValidator<GenerateIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var defaults = reader.ReadStructure(body, "defaults");
        var command = new GenerateIntrastatDeclarationCommand
        {
            Flow = reader.ReadString(body, "flow"),
            Year = reader.ReadInt(body, "year"),
            Periodicity = reader.ReadString(body, "periodicity"),
            Period = reader.ReadInt(body, "period"),
            IncludesStatisticalData = reader.ReadBoolean(body, "includes_statistical_data"),
            HasAnnualFlowsAbove20Million = reader.ReadBoolean(body, "has_annual_flows_above_20_million"),
            UnclassifiedAs = reader.ReadString(body, "unclassified_as"),
            Defaults = defaults.Value is { ValueKind: JsonValueKind.Object } section ? Defaults(reader, section) : new IntrastatLineDefaults(),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveIntrastatLineCommand"/>.</summary>
    /// <param name="declarationId">The declaration.</param>
    /// <param name="lineId">The line to change; <see langword="null"/> to add one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveIntrastatLineCommand> LineAsync(Guid declarationId, Guid? lineId, JsonElement body, IValidator<SaveIntrastatLineCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveIntrastatLineCommand
        {
            DeclarationId = declarationId,
            LineId = lineId,
            Section = reader.ReadInt(body, "section"),
            PartnerCountryCode = reader.ReadString(body, "partner_country_code"),
            PartnerVatNumber = reader.ReadString(body, "partner_vat_number"),
            AmountEur = reader.ReadDecimal(body, "amount_eur"),
            AmountCurrency = reader.ReadDecimal(body, "amount_currency"),
            TransactionNatureA = reader.ReadString(body, "transaction_nature_a"),
            TransactionNatureB = reader.ReadString(body, "transaction_nature_b"),
            Cn8Code = reader.ReadString(body, "cn8_code"),
            NetMassKg = reader.ReadDecimal(body, "net_mass_kg"),
            SupplementaryUnits = reader.ReadDecimal(body, "supplementary_units"),
            StatisticalValueEur = reader.ReadDecimal(body, "statistical_value_eur"),
            DeliveryTerms = reader.ReadString(body, "delivery_terms"),
            TransportMode = reader.ReadString(body, "transport_mode"),
            GoodsCountryCode = reader.ReadString(body, "goods_country_code"),
            OriginCountryCode = reader.ReadString(body, "origin_country_code"),
            ProvinceCode = reader.ReadString(body, "province_code"),
            InvoiceNumber = reader.ReadString(body, "invoice_number"),
            InvoiceDate = reader.ReadDateOnly(body, "invoice_date"),
            ServiceCode = reader.ReadString(body, "service_code"),
            SupplyMode = reader.ReadString(body, "supply_mode"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            PaymentCountryCode = reader.ReadString(body, "payment_country_code"),
            CorrectedMonth = reader.ReadInt(body, "corrected_month"),
            CorrectedQuarter = reader.ReadInt(body, "corrected_quarter"),
            CorrectedYear = reader.ReadInt(body, "corrected_year"),
            Sign = reader.ReadString(body, "sign"),
            CorrectedCustomsSection = reader.ReadString(body, "corrected_customs_section"),
            CorrectedProtocolYear = reader.ReadInt(body, "corrected_protocol_year"),
            CorrectedProtocolNumber = reader.ReadString(body, "corrected_protocol_number"),
            CorrectedLineNumber = reader.ReadInt(body, "corrected_line_number"),
            IsCancellation = reader.ReadBoolean(body, "is_cancellation"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SubmitIntrastatDeclarationCommand"/>.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SubmitIntrastatDeclarationCommand> SubmitAsync(Guid id, JsonElement body, IValidator<SubmitIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SubmitIntrastatDeclarationCommand
        {
            Id = id,
            ProtocolNumber = reader.ReadString(body, "protocol_number"),
            SubmittedAt = reader.ReadDate(body, "submitted_at"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="TransmitIntrastatDeclarationCommand"/>.</summary>
    /// <param name="id">The declaration.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<TransmitIntrastatDeclarationCommand> TransmitAsync(Guid id, JsonElement body, IValidator<TransmitIntrastatDeclarationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new TransmitIntrastatDeclarationCommand
        {
            Id = id,
            File = FileRequest(reader, body, "file_channel"),
            TransmissionChannel = reader.ReadString(body, "transmission_channel"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="ExportIntrastatDeclarationsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ExportIntrastatDeclarationsCommand> ExportAsync(JsonElement body, IValidator<ExportIntrastatDeclarationsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new ExportIntrastatDeclarationsCommand
        {
            DeclarationIds = reader.ReadStringList(body, "declaration_ids"),
            File = FileRequest(reader, body, "channel"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveIntrastatProductProfileCommand"/>.</summary>
    /// <param name="productId">The product.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveIntrastatProductProfileCommand> ProductProfileAsync(Guid productId, JsonElement body, IValidator<SaveIntrastatProductProfileCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveIntrastatProductProfileCommand
        {
            ProductId = productId,
            SupplyKind = reader.ReadString(body, "supply_kind"),
            Cn8Code = reader.ReadString(body, "cn8_code"),
            NetMassKg = reader.ReadDecimal(body, "net_mass_kg"),
            SupplementaryUnitsPerUnit = reader.ReadDecimal(body, "supplementary_units_per_unit"),
            ServiceCode = reader.ReadString(body, "service_code"),
            OriginCountryCode = reader.ReadString(body, "origin_country_code"),
            OriginProvinceCode = reader.ReadString(body, "origin_province_code"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static IntrastatFileRequest FileRequest(JsonFieldReader reader, JsonElement body, string channelField) => new()
    {
        Channel = reader.ReadString(body, channelField),
        UserCode = reader.ReadString(body, "user_code"),
        CustomsSectionCode = reader.ReadString(body, "customs_section_code"),
        SenderCode = reader.ReadString(body, "sender_code"),
        SiteProgressive = reader.ReadInt(body, "site_progressive"),
        TransmissionDate = reader.ReadDateOnly(body, "transmission_date"),
        Sequence = reader.ReadString(body, "sequence"),
    };

    private static IntrastatLineDefaults Defaults(JsonFieldReader reader, JsonElement section) => new()
    {
        TransactionNatureA = reader.ReadString(section, "transaction_nature_a", "defaults.transaction_nature_a").Value,
        TransactionNatureB = reader.ReadString(section, "transaction_nature_b", "defaults.transaction_nature_b").Value,
        DeliveryTerms = reader.ReadString(section, "delivery_terms", "defaults.delivery_terms").Value,
        TransportMode = reader.ReadString(section, "transport_mode", "defaults.transport_mode").Value,
        ProvinceCode = reader.ReadString(section, "province_code", "defaults.province_code").Value,
        PaymentCountryCode = reader.ReadString(section, "payment_country_code", "defaults.payment_country_code").Value,
        ServiceCode = reader.ReadString(section, "service_code", "defaults.service_code").Value,
    };
}
