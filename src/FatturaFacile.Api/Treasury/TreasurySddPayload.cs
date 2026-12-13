// <copyright file="TreasurySddPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Treasury.Common;
using FatturaFacile.Application.Treasury.SddCollections;
using FatturaFacile.Application.Treasury.Seda;
using FluentValidation;

namespace FatturaFacile.Api.Treasury;

/// <summary>Reads the bodies of the SEPA collection and SEDA endpoints.</summary>
public static class TreasurySddPayload
{
    /// <summary>Reads a single notice.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SendSddPreNotificationCommand> NoticeAsync(JsonElement body, IValidator<SendSddPreNotificationCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SendSddPreNotificationCommand
        {
            ReceivableItemId = reader.ReadGuid(body, "receivable_item_id"),
            CollectionDate = reader.ReadDateOnly(body, "collection_date"),
            Channel = reader.ReadString(body, "channel"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a notice run.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<GenerateSddPreNotificationsCommand> NoticeRunAsync(JsonElement body, IValidator<GenerateSddPreNotificationsCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateSddPreNotificationsCommand
        {
            CollectionDate = reader.ReadDateOnly(body, "collection_date"),
            Scheme = reader.ReadString(body, "scheme"),
            Channel = reader.ReadString(body, "channel"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a new batch.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<CreateSddBatchCommand> BatchAsync(JsonElement body, IValidator<CreateSddBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateSddBatchCommand
        {
            BankAccountId = reader.ReadGuid(body, "bank_account_id"),
            Scheme = reader.ReadString(body, "scheme"),
            CollectionDate = reader.ReadDateOnly(body, "collection_date"),
            ReceivableItemIds = reader.ReadStringList(body, "receivable_item_ids"),
            CreditorIdentifier = reader.ReadString(body, "creditor_identifier"),
            CbiCuc = reader.ReadString(body, "cbi_cuc"),
            WaivePrenotification = reader.ReadBoolean(body, "waive_prenotification"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a settlement, whose body is optional.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<SettleSddBatchCommand> SettlementAsync(Guid id, JsonElement? body, IValidator<SettleSddBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var date = body is { ValueKind: JsonValueKind.Object } value ? reader.ReadDateOnly(value, "value_date") : default;
        return reader.EnsureTypesAsync(new SettleSddBatchCommand(id, date), validator, cancellationToken);
    }

    /// <summary>Reads a SEDA request.</summary>
    /// <param name="mandateId">The mandate.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<RequestSedaAlignmentCommand> SedaAsync(Guid mandateId, JsonElement body, IValidator<RequestSedaAlignmentCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RequestSedaAlignmentCommand { MandateId = mandateId, Type = reader.ReadString(body, "type"), Reason = reader.ReadString(body, "reason") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads a SEDA answer, sent as a JSON body or as a multipart form with the report file.</summary>
    /// <param name="request">The request.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The command.</returns>
    public static Task<ImportSedaResponseCommand> SedaResponseAsync(HttpRequest request, IValidator<ImportSedaResponseCommand> validator, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return SedaResponseCoreAsync(request, validator, cancellationToken);
    }

    private static async Task<ImportSedaResponseCommand> SedaResponseCoreAsync(HttpRequest request, IValidator<ImportSedaResponseCommand> validator, CancellationToken cancellationToken)
    {
        TreasuryUpload? upload = null;
        JsonElement body;
        if (request.HasFormContentType)
        {
            var form = await request.ReadFormAsync(cancellationToken).ConfigureAwait(false);
            upload = await TreasuryFilingPayload.UploadAsync(form.Files.GetFile("file"), cancellationToken).ConfigureAwait(false);
            body = TreasuryFilingPayload.ToJson(form);
        }
        else
        {
            body = await request.ReadFromJsonAsync<JsonElement>(cancellationToken).ConfigureAwait(false);
        }

        var reader = new JsonFieldReader();
        var command = new ImportSedaResponseCommand
        {
            File = upload,
            MessageId = reader.ReadGuid(body, "message_id"),
            Accepted = reader.ReadBoolean(body, "accepted"),
            Code = reader.ReadString(body, "code"),
        };
        return await reader.EnsureTypesAsync(command, validator, cancellationToken).ConfigureAwait(false);
    }
}
