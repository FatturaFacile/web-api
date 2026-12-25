// <copyright file="WithholdingRecipientPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.WithholdingRecipients;
using FluentValidation;

namespace FatturaFacile.Api.WithholdingRecipients;

/// <summary>Reads the bodies of the requests of the withholding recipients module.</summary>
public static class WithholdingRecipientPayload
{
    /// <summary>Reads the body of <see cref="SaveRecipientCommand"/>.</summary>
    /// <param name="id">The recipient to change; <see langword="null"/> to register one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveRecipientCommand> RecipientAsync(Guid? id, JsonElement body, IValidator<SaveRecipientCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveRecipientCommand
        {
            Id = id,
            ContactId = reader.ReadGuid(body, "contact_id"),
            DisplayName = reader.ReadString(body, "display_name"),
            Regime = reader.ReadString(body, "regime"),
            TaxCode = reader.ReadString(body, "tax_code"),
            VatNumber = reader.ReadString(body, "vat_number"),
            AvsNumber = reader.ReadString(body, "avs_number"),
            BirthDate = reader.ReadDateOnly(body, "birth_date"),
            CountryOfResidence = reader.ReadString(body, "country_of_residence"),
            Canton = reader.ReadString(body, "canton"),
            EnasarcoMandate = reader.ReadString(body, "enasarco_mandate"),
            FirrEnabled = reader.ReadBoolean(body, "firr_enabled"),
            IsCulturalSector = reader.ReadBoolean(body, "is_cultural_sector"),
            ActivityType = reader.ReadString(body, "activity_type"),
            CuCausal = reader.ReadString(body, "cu_causal"),
            ThirdPartyYtdIncome = reader.ReadDecimal(body, "third_party_ytd_income"),
            ThirdPartyIncomeYear = reader.ReadInt(body, "third_party_income_year"),
            ThirdPartyDeclaredOn = reader.ReadDateOnly(body, "third_party_declared_on"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SaveRecipientCertificateCommand"/>.</summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SaveRecipientCertificateCommand> CertificateAsync(Guid recipientId, JsonElement body, IValidator<SaveRecipientCertificateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SaveRecipientCertificateCommand
        {
            RecipientId = recipientId,
            FiscalYear = reader.ReadInt(body, "fiscal_year").Value,
            ReceivedOn = reader.ReadDateOnly(body, "received_on").Value,
            ValidFrom = reader.ReadDateOnly(body, "valid_from").Value,
            ValidTo = reader.ReadDateOnly(body, "valid_to").Value,
            PecMessageId = reader.ReadString(body, "pec_message_id").Value,
            PecArchiveReference = reader.ReadString(body, "pec_archive_reference").Value,
            Notes = reader.ReadString(body, "notes").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="SimulateCompensationQuery"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The query validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The query.</returns>
    public static Task<SimulateCompensationQuery> SimulationAsync(JsonElement body, IValidator<SimulateCompensationQuery> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var facts = new CompensationFacts
        {
            Regime = reader.ReadString(body, "regime").Value,
            GrossAmount = reader.ReadDecimal(body, "gross_amount").Value,
            PaymentDate = reader.ReadDateOnly(body, "payment_date").Value,
            ServiceDate = reader.ReadDateOnly(body, "service_date").Value,
            PerformanceDays = reader.ReadInt(body, "performance_days").Value,
            AcquisitionExpenses = reader.ReadDecimal(body, "acquisition_expenses").Value,
            BirthDate = reader.ReadDateOnly(body, "birth_date").Value,
            TaxCode = reader.ReadString(body, "tax_code").Value,
            EnasarcoMandate = reader.ReadString(body, "enasarco_mandate").Value,
            FirrEnabled = reader.ReadBoolean(body, "firr_enabled").Value,
            IsCulturalSector = reader.ReadBoolean(body, "is_cultural_sector").Value,
            ActivityType = reader.ReadString(body, "activity_type").Value,
            HasReducedCertificate = reader.ReadBoolean(body, "has_reduced_certificate").Value,
            PriorCompanyIncome = reader.ReadDecimal(body, "prior_company_income").Value,
            ThirdPartyIncome = reader.ReadDecimal(body, "third_party_income").Value,
            PriorAvsBase = reader.ReadDecimal(body, "prior_avs_base").Value,
            Canton = reader.ReadString(body, "canton").Value,
        };
        var query = new SimulateCompensationQuery(reader.ReadGuid(body, "recipient_profile_id").Value, facts);
        return reader.EnsureTypesAsync(query, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PostRecipientPaymentCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PostRecipientPaymentCommand> PaymentAsync(JsonElement body, IValidator<PostRecipientPaymentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PostRecipientPaymentCommand(Payment(reader, body, string.Empty));
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PostRecipientPaymentBatchCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PostRecipientPaymentBatchCommand> BatchAsync(JsonElement body, IValidator<PostRecipientPaymentBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var items = reader.ReadArray(body, "items").Value;
        var command = new PostRecipientPaymentBatchCommand(
            items is null ? null : [.. items.Select((item, index) => Payment(reader, item, string.Create(CultureInfo.InvariantCulture, $"items.{index}.")))]);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of an INL communication.</summary>
    /// <param name="recipientId">The recipient.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateInlNotificationCommand> InlAsync(Guid recipientId, JsonElement body, IValidator<GenerateInlNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateInlNotificationCommand
        {
            RecipientId = recipientId,
            WorkStartDate = reader.ReadDateOnly(body, "work_start_date").Value,
            WorkEndDate = reader.ReadDateOnly(body, "work_end_date").Value,
            ActivityDescription = reader.ReadString(body, "activity_description").Value,
            WorkPlace = reader.ReadString(body, "work_place").Value,
            EstimatedCompensation = reader.ReadDecimal(body, "estimated_compensation").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body that records a sent INL communication.</summary>
    /// <param name="id">The communication.</param>
    /// <param name="body">The request body; it may be empty.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<MarkInlNotificationSentCommand> MarkSentAsync(Guid id, JsonElement body, IValidator<MarkInlNotificationSentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new MarkInlNotificationSentCommand(id, reader.ReadString(body, "protocol_reference").Value, reader.ReadDate(body, "sent_at").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body that generates the annual records.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The validator of the command.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateCuRecordsCommand> AnnualAsync(JsonElement body, IValidator<GenerateCuRecordsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateCuRecordsCommand(reader.ReadInt(body, "tax_year").Value, reader.ReadGuid(body, "recipient_profile_id").Value);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static RecipientPaymentInput Payment(JsonFieldReader reader, JsonElement body, string prefix) => new()
    {
        RecipientProfileId = reader.ReadGuid(body, "recipient_profile_id", prefix + "recipient_profile_id").Value,
        GrossAmount = reader.ReadDecimal(body, "gross_amount", prefix + "gross_amount").Value,
        PaymentDate = reader.ReadDateOnly(body, "payment_date", prefix + "payment_date").Value,
        ServiceDate = reader.ReadDateOnly(body, "service_date", prefix + "service_date").Value,
        DocumentNumber = reader.ReadString(body, "document_number", prefix + "document_number").Value,
        PaymentReference = reader.ReadString(body, "payment_reference", prefix + "payment_reference").Value,
        PerformanceDays = reader.ReadInt(body, "performance_days", prefix + "performance_days").Value,
        AcquisitionExpenses = reader.ReadDecimal(body, "acquisition_expenses", prefix + "acquisition_expenses").Value,
        Notes = reader.ReadString(body, "notes", prefix + "notes").Value,
    };
}
