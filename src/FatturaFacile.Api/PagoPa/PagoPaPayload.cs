// <copyright file="PagoPaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PagoPa;
using FluentValidation;

namespace FatturaFacile.Api.PagoPa;

/// <summary>Reads the bodies of the requests of PagoPA.</summary>
public static class PagoPaPayload
{
    /// <summary>Reads the body of <see cref="SavePagoPaConfigCommand"/>.</summary>
    /// <param name="id">The configuration to change; <see langword="null"/> to create one.</param>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SavePagoPaConfigCommand> ConfigAsync(Guid? id, JsonElement body, IValidator<SavePagoPaConfigCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SavePagoPaConfigCommand
        {
            Id = id,
            CompanyId = reader.ReadGuid(body, "company_id"),
            CreditorFiscalCode = reader.ReadString(body, "creditor_fiscal_code"),
            CreditorName = reader.ReadString(body, "creditor_name"),
            StationId = reader.ReadString(body, "station_id"),
            IntermediaryId = reader.ReadString(body, "intermediary_id"),
            ApplicationCode = reader.ReadString(body, "application_code"),
            AuxDigit = reader.ReadString(body, "aux_digit"),
            SegregationCode = reader.ReadString(body, "segregation_code"),
            CbillCode = reader.ReadString(body, "cbill_code"),
            Transport = reader.ReadString(body, "transport"),
            Provider = reader.ReadString(body, "provider"),
            GpdBaseUrl = reader.ReadString(body, "gpd_base_url"),
            AcaBaseUrl = reader.ReadString(body, "aca_base_url"),
            FdrBaseUrl = reader.ReadString(body, "fdr_base_url"),
            ApiKey = reader.ReadString(body, "api_key"),
            MtlsCertificatePem = reader.ReadString(body, "mtls_certificate_pem"),
            MtlsPrivateKeyPem = reader.ReadString(body, "mtls_private_key_pem"),
            AppIoServiceId = reader.ReadString(body, "app_io_service_id"),
            AppIoApiKey = reader.ReadString(body, "app_io_api_key"),
            DefaultIban = reader.ReadString(body, "default_iban"),
            SecondaryIban = reader.ReadString(body, "secondary_iban"),
            SplitRules = Splits(reader, body, "split_rules"),
            WebhookSecret = reader.ReadString(body, "webhook_secret"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="CreatePagoPaDebtPositionCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreatePagoPaDebtPositionCommand> DebtPositionAsync(JsonElement body, IValidator<CreatePagoPaDebtPositionCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreatePagoPaDebtPositionCommand
        {
            ConfigId = reader.ReadGuid(body, "config_id").Value,
            InvoiceId = reader.ReadGuid(body, "invoice_id").Value,
            CustomerId = reader.ReadGuid(body, "customer_id").Value,
            DebtorFiscalCode = reader.ReadString(body, "debtor_fiscal_code").Value,
            DebtorFullName = reader.ReadString(body, "debtor_full_name").Value,
            AmountCents = reader.ReadDecimal(body, "amount_cents").Value,
            Causale = reader.ReadString(body, "causale").Value,
            DueDate = reader.ReadDateOnly(body, "due_date").Value,
            ValidityDate = reader.ReadDateOnly(body, "validity_date").Value,
            Installments = reader.ReadArray(body, "installments").Select((item, index) => Installment(reader, item, index)).Value,
            Splits = Splits(reader, body, "splits").Value,
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the body of <see cref="PublishPagoPaDebtPositionsCommand"/>.</summary>
    /// <param name="body">The request body.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<PublishPagoPaDebtPositionsCommand> PublishAsync(JsonElement body, IValidator<PublishPagoPaDebtPositionsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new PublishPagoPaDebtPositionsCommand(
            reader.ReadGuid(body, "config_id").Value,
            reader.ReadNullableGuidList(body, "ids").Value,
            reader.ReadNullableGuidList(body, "invoice_ids").Value,
            reader.ReadBoolean(body, "notify_app_io").Value ?? false);
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<IReadOnlyList<PagoPaSplitInput>?> Splits(JsonFieldReader reader, JsonElement body, string name) =>
        reader.ReadArray(body, name).Select((item, index) => Split(reader, item, name, index));

    private static PagoPaSplitInput Split(JsonFieldReader reader, JsonElement item, string name, int index)
    {
        var key = string.Create(CultureInfo.InvariantCulture, $"{name}.{index}");
        return new PagoPaSplitInput(
            reader.ReadString(item, "iban", key + ".iban"),
            reader.ReadString(item, "label", key + ".label"),
            reader.ReadString(item, "kind", key + ".kind"),
            reader.ReadDecimal(item, "percentage", key + ".percentage"),
            reader.ReadDecimal(item, "amount_cents", key + ".amount_cents"));
    }

    private static PagoPaInstallmentInput Installment(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = string.Create(CultureInfo.InvariantCulture, $"installments.{index}");
        return new PagoPaInstallmentInput(
            reader.ReadDecimal(item, "amount_cents", key + ".amount_cents"),
            reader.ReadDateOnly(item, "due_date", key + ".due_date"));
    }
}
