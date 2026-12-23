// <copyright file="PagoPaPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Api.Treasury;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PagoPa;
using FluentValidation;

namespace FatturaFacile.Api.PagoPa;

/// <summary>Reads the bodies of the requests of PagoPA.</summary>
public static class PagoPaPayload
{
    private const int BodyPayloadMaxLength = 2_000_000;
    private const long FileMaxBytes = 5120L * 1024;

    private static readonly string[] AllowedExtensions = [".xml", ".json", ".txt"];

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

    /// <summary>
    /// Reads a receipt or a flow of the settlement, sent as a JSON body or as a multipart form with the document in the "file" part
    /// (at most 5120 kilobytes, xml, json or txt).
    /// </summary>
    /// <typeparam name="TCommand">The command.</typeparam>
    /// <param name="request">The request.</param>
    /// <param name="create">Builds the command from the configuration, the format and the payload.</param>
    /// <param name="validator">The command validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The checked command.</returns>
    public static Task<TCommand> IngestAsync<TCommand>(HttpRequest request, Func<Guid?, string?, string?, TCommand> create, IValidator<TCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        ArgumentNullException.ThrowIfNull(create);
        return IngestCoreAsync(request, create, validator, cancellationToken);
    }

    /// <summary>Reads the optional body of a reconciliation.</summary>
    /// <param name="flowId">The flow of the route, or <see langword="null"/> when the body names it.</param>
    /// <param name="body">The request body, if there is one.</param>
    /// <param name="namedInBody">Whether the flow is named by "fdr_flow_id" of the body.</param>
    /// <returns>The command.</returns>
    /// <exception cref="RequestValidationException">An identifier of the body is not one.</exception>
    public static ReconcilePagoPaFdrFlowCommand Reconcile(Guid? flowId, JsonElement? body, bool namedInBody)
    {
        var reader = new JsonFieldReader();
        var named = flowId;
        Guid? line = null;
        if (body is { ValueKind: JsonValueKind.Object } value)
        {
            line = reader.ReadGuid(value, "bank_statement_line_id").Value;
            if (namedInBody)
            {
                named = reader.ReadGuid(value, "fdr_flow_id").Value;
            }
        }

        return reader.TypeErrors.Count > 0
            ? throw new RequestValidationException(reader.TypeErrors)
            : new ReconcilePagoPaFdrFlowCommand(named, line, namedInBody);
    }

    private static async Task<TCommand> IngestCoreAsync<TCommand>(HttpRequest request, Func<Guid?, string?, string?, TCommand> create, IValidator<TCommand> validator, CancellationToken cancellationToken)
    {
        string? fileText = null;
        JsonElement body;
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            fileText = await ReadFileAsync(form.Files.GetFile("file"), cancellationToken).ConfigureAwait(false);
            body = TreasuryFilingPayload.ToJson(form);
        }
        else
        {
            body = await request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
        }

        var reader = new JsonFieldReader();
        var payload = reader.ReadString(body, "payload").Value;
        if (payload is { Length: > BodyPayloadMaxLength })
        {
            throw RequestValidationException.ForField("payload", "The payload field must not be greater than 2000000 characters.");
        }

        var command = create(reader.ReadGuid(body, "config_id").Value, reader.ReadString(body, "format").Value, payload ?? fileText);
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }

    private static async Task<string?> ReadFileAsync(IFormFile? file, CancellationToken cancellationToken)
    {
        if (file is null)
        {
            return null;
        }

        if (file.Length > FileMaxBytes)
        {
            throw RequestValidationException.ForField(nameof(file), "The file field must not be greater than 5120 kilobytes.");
        }

        if (!AllowedExtensions.Contains(Path.GetExtension(file.FileName), StringComparer.OrdinalIgnoreCase))
        {
            throw RequestValidationException.ForField(nameof(file), "The file field must be a file of type: xml, json, txt.");
        }

        var reader = new StreamReader(file.OpenReadStream());
        using (reader)
        {
            return await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);
        }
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
