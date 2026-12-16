// <copyright file="DebtNoticePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.DebtCollection.Batches;
using FatturaFacile.Application.DebtCollection.Notices;
using FatturaFacile.Application.DebtCollection.Proposals;
using FatturaFacile.Application.DebtCollection.Templates;
using FatturaFacile.Application.Messaging;
using FluentValidation;

namespace FatturaFacile.Api.DebtCollection;

/// <summary>Reads the bodies and the query strings of the notice, proposal, text and batch endpoints of the dunning module.</summary>
public static class DebtNoticePayload
{
    /// <summary>Reads the filters of the list of notices.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static NoticeFilters NoticeFilter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new NoticeFilters
        {
            CustomerId = Text(query, "customer_id"),
            Status = Text(query, "status"),
            Level = Text(query, "level"),
            Kind = Text(query, "kind"),
            BatchId = Text(query, "batch_id"),
        };
    }

    /// <summary>Reads the filters of the proposal.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListProposalsQuery Proposal(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListProposalsQuery
        {
            AsOf = Text(query, "as_of"),
            Jurisdiction = Text(query, "jurisdiction"),
            Currency = Text(query, "currency"),
            CustomerId = Text(query, "customer_id"),
            Level = Text(query, "level"),
            IncludeExcluded = Text(query, "include_excluded"),
            Search = Text(query, "search"),
        };
    }

    /// <summary>Reads the filters of the list of texts.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The query.</returns>
    public static ListTemplatesQuery Templates(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ListTemplatesQuery { Code = Text(query, "code"), Locale = Text(query, "locale") };
    }

    /// <summary>Reads the edit of a text.</summary>
    /// <param name="id">The text.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<UpdateTemplateCommand> TemplateAsync(Guid id, JsonElement body, IValidator<UpdateTemplateCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new UpdateTemplateCommand { Id = id, Subject = reader.ReadString(body, "subject"), Body = reader.ReadString(body, "body") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to generate notices from the proposal.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<GenerateNoticesCommand> GenerateAsync(JsonElement body, IValidator<GenerateNoticesCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new GenerateNoticesCommand
        {
            Groups = Groups(reader, body),
            AsOf = reader.ReadDateOnly(body, "as_of"),
            Channel = reader.ReadString(body, "channel"),
            Locale = reader.ReadString(body, "locale"),
            PostCharges = reader.ReadBoolean(body, "post_charges"),
            Dispatch = reader.ReadBoolean(body, "dispatch"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to send a notice.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="body">The body, possibly empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<SendNoticeCommand> SendAsync(Guid id, JsonElement? body, IValidator<SendNoticeCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new SendNoticeCommand { Id = id, Channel = reader.ReadString(JsonBody.OrEmpty(body), "channel") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to record a PEC receipt.</summary>
    /// <param name="id">The notice.</param>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RecordPecReceiptCommand> ReceiptAsync(Guid id, JsonElement body, IValidator<RecordPecReceiptCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RecordPecReceiptCommand
        {
            Id = id,
            Kind = reader.ReadString(body, "kind"),
            MessageId = reader.ReadString(body, "message_id"),
            ReceivedAt = reader.ReadDate(body, "received_at"),
            Notes = reader.ReadString(body, "notes"),
        };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to dispatch notices in bulk.</summary>
    /// <param name="body">The body.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<CreateBatchCommand> BatchAsync(JsonElement body, IValidator<CreateBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new CreateBatchCommand { NoticeIds = reader.ReadStringList(body, "notice_ids"), Channel = reader.ReadString(body, "channel") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    /// <summary>Reads the request to retry a batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="body">The body, possibly empty.</param>
    /// <param name="validator">The validator.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The validated command.</returns>
    public static Task<RetryBatchCommand> RetryAsync(Guid id, JsonElement? body, IValidator<RetryBatchCommand> validator, CancellationToken cancellationToken)
    {
        var reader = new JsonFieldReader();
        var command = new RetryBatchCommand { Id = id, Channel = reader.ReadString(JsonBody.OrEmpty(body), "channel") };
        return reader.EnsureTypesAsync(command, validator, cancellationToken);
    }

    private static Optional<string?> Text(IQueryCollection query, string name) =>
        query.TryGetValue(name, out var values) && values.Count > 0 && !string.IsNullOrEmpty(values[0])
            ? new Optional<string?>(values[0])
            : default;

    private static Optional<IReadOnlyList<NoticeGroupFields>?> Groups(JsonFieldReader reader, JsonElement body)
    {
        var raw = reader.ReadArray(body, "groups");
        if (!raw.HasValue)
        {
            return default;
        }

        IReadOnlyList<NoticeGroupFields>? groups = raw.Value?.Select((item, index) => Group(reader, item, index)).ToList();
        return new Optional<IReadOnlyList<NoticeGroupFields>?>(groups);
    }

    private static NoticeGroupFields Group(JsonFieldReader reader, JsonElement item, int index)
    {
        string Key(string field) => "groups." + index.ToString(CultureInfo.InvariantCulture) + "." + field;
        return new NoticeGroupFields
        {
            CustomerId = reader.ReadGuid(item, "customer_id", Key("customer_id")),
            Currency = reader.ReadString(item, "currency", Key("currency")),
            Level = reader.ReadInt(item, "level", Key("level")),
            ReceivableItemIds = reader.ReadStringList(item, "receivable_item_ids"),
        };
    }
}
