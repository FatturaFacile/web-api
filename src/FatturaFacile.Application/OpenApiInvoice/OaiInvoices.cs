// <copyright file="OaiInvoices.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The invoices of the active company and their timeline.</summary>
/// <param name="invoices">The invoices.</param>
/// <param name="events">The timeline entries.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class OaiInvoices(
    IRepository<OaiInvoice> invoices,
    IRepository<OaiInvoiceEvent> events,
    OaiStore store,
    IDateTimeProvider clock,
    IMapper mapper)
{
    private const string Incoming = "incoming";

    /// <summary>Applies an answer of the service. A member left out keeps the stored value; country and direction are kept.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The invoice as the service describes it.</param>
    /// <param name="syncedAt">The instant of the answer.</param>
    public static void Apply(OaiInvoice row, JsonObject answer, DateTime syncedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        var details = answer["details"] as JsonObject;
        var sender = answer["sender"] as JsonObject;
        row.RemoteId = OaiText.Cut(OaiRemoteValues.Text(answer, "id"), 80) ?? row.RemoteId;
        row.State = OaiInvoiceStates.FromRemote(OaiText.Read(answer, "state")) ?? row.State;
        row.ExternalStatus = OaiText.Cut(OaiRemoteValues.Text(details, "sdi_status", "external_status"), 30) ?? row.ExternalStatus;
        row.FiscalId = OaiText.Cut(OaiRemoteValues.Text(answer, "fiscal_id") ?? OaiRemoteValues.Text(sender, "fiscal_id"), 40) ?? row.FiscalId;
        row.DocumentType = OaiText.Cut(OaiRemoteValues.Text(answer, "type"), 10) ?? row.DocumentType;
        row.DocumentNumber = OaiText.Cut(OaiRemoteValues.Text(answer, "document_number"), 60) ?? row.DocumentNumber;
        row.IssueDate = OaiRemoteValues.Day(OaiRemoteValues.Text(answer, "issue_date") ?? OaiRemoteValues.Text(details, "invoice_date")) ?? row.IssueDate;
        row.Currency = OaiText.Cut(OaiRemoteValues.Text(answer, "currency"), 3) ?? row.Currency;
        row.TotalAmountExcludingTax = OaiRemoteValues.Amount(answer, "total_amount_excluding_tax", "amount_excluding_tax") ?? row.TotalAmountExcludingTax;
        row.TotalTaxAmount = OaiRemoteValues.Amount(answer, "total_tax_amount", "tax_amount") ?? row.TotalTaxAmount;
        row.TotalAmountIncludingTax = OaiRemoteValues.Amount(answer, "total_amount_including_tax", "amount_including_tax") ?? row.TotalAmountIncludingTax;
        row.TransmissionId = OaiText.Cut(OaiRemoteValues.Text(answer, "transmission_id"), 80) ?? row.TransmissionId;
        row.SenderJson = sender?.ToJsonString() ?? row.SenderJson;
        row.RecipientJson = (answer["recipient"] as JsonObject)?.ToJsonString() ?? row.RecipientJson;
        row.DetailsJson = details?.ToJsonString() ?? row.DetailsJson;
        if (answer["attachments"] is JsonArray attachments)
        {
            row.AttachmentsJson = Attachments(row.AttachmentsJson, attachments);
        }

        row.Simulated = row.Simulated || OaiText.ReadBool(details, "simulated") == true;
        row.LastSyncedAt = syncedAt;
    }

    /// <summary>Records the lifecycle response sent for an invoice; saved with the unit of work.</summary>
    /// <param name="row">The invoice.</param>
    /// <param name="response">The response sent.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordResponseAsync(OaiInvoice row, JsonObject response, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(response);
        var status = OaiText.Read(response, "status");
        var entry = Entry(row, OaiInvoiceEventSources.Api, OaiText.Read(response, "reason") ?? status, occurredAt: null);
        entry.ExternalStatus = OaiText.Cut(status, 30);
        entry.PayloadJson = OaiRedactor.Redact(response)?.ToJsonString();
        return events.AddAsync(entry, cancellationToken);
    }

    /// <summary>Gets an invoice of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked invoice.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The company has no such invoice.</exception>
    public async Task<OaiInvoice> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var row = await invoices.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == company ? row : throw OaiErrors.InvoiceNotFound();
    }

    /// <summary>Creates or updates the invoice of a remote row and records a change of state; saved with the unit of work.</summary>
    /// <param name="country">The country.</param>
    /// <param name="answer">The invoice.</param>
    /// <param name="source">The source of the timeline entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row and whether it was added.</returns>
    public Task<(OaiInvoice Row, bool IsNew)> UpsertAsync(string country, JsonObject answer, string source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(answer);
        return UpsertCoreAsync(country, answer, source, cancellationToken);
    }

    /// <summary>Applies an answer to an invoice and records a change of state or status.</summary>
    /// <param name="row">The tracked invoice.</param>
    /// <param name="answer">The invoice as the service describes it.</param>
    /// <param name="source">The source of the timeline entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAndRecordAsync(OaiInvoice row, JsonObject answer, string source, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        return ApplyAndRecordCoreAsync(row, answer, source, cancellationToken);
    }

    /// <summary>Adds a local timeline entry with the current state of an invoice; saved with the unit of work.</summary>
    /// <param name="row">The invoice.</param>
    /// <param name="message">The message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task RecordAsync(OaiInvoice row, string? message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return events.AddAsync(Entry(row, OaiInvoiceEventSources.Local, message, occurredAt: null), cancellationToken);
    }

    /// <summary>Marks a transmission as given up and records it; saved with the unit of work.</summary>
    /// <param name="row">The invoice.</param>
    /// <param name="code">The error code.</param>
    /// <param name="message">The error message.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task FailAsync(OaiInvoice row, string code, string message, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        row.State = OaiInvoiceStates.Failed;
        row.ErrorCode = OaiText.Cut(code, 60);
        row.ErrorMessage = OaiText.Cut(message, 2000);
        row.ClaimedAt = null;
        row.NextAttemptAt = null;
        return RecordAsync(row, message, cancellationToken);
    }

    /// <summary>Lists the timeline of an invoice, oldest first.</summary>
    /// <param name="invoiceId">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries.</returns>
    public async Task<IReadOnlyList<OaiInvoiceEventDto>> TimelineAsync(Guid invoiceId, CancellationToken cancellationToken)
    {
        var found = await events.ListAsync(e => e.InvoiceId == invoiceId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderBy(e => e.OccurredAt).ThenBy(e => e.CreatedAt).ThenBy(e => e.Id).Select(mapper.Map<OaiInvoiceEventDto>)];
    }

    /// <summary>Presents an invoice with its timeline.</summary>
    /// <param name="row">The invoice.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The presentation of the row.</returns>
    public Task<OaiInvoiceDto> DetailAsync(OaiInvoice row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return DetailCoreAsync(row, cancellationToken);
    }

    /// <summary>Takes the answered list; a file already fetched stays on the entry of the same name and size.</summary>
    /// <param name="stored">The stored list.</param>
    /// <param name="answered">The answered list.</param>
    /// <returns>The list to store.</returns>
    private static string Attachments(string? stored, JsonArray answered)
    {
        var known = (string.IsNullOrWhiteSpace(stored) ? null : JsonNode.Parse(stored)) as JsonArray ?? [];
        var list = new JsonArray([.. answered.OfType<JsonObject>().Select(a => a.DeepClone())]);
        for (var index = 0; index < list.Count && index < known.Count; index++)
        {
            var current = (JsonObject)list[index]!;
            if (known[index] is JsonObject previous && previous["stored_path"] is { } path
                && SameFile(previous, current))
            {
                current["stored_path"] = path.DeepClone();
                current["stored_at"] = previous["stored_at"]?.DeepClone();
            }
        }

        return list.ToJsonString();
    }

    private static bool SameFile(JsonObject left, JsonObject right) =>
        string.Equals(OaiText.Read(left, "fileName"), OaiText.Read(right, "fileName"), StringComparison.Ordinal)
        && string.Equals(OaiText.Read(left, "fileSize"), OaiText.Read(right, "fileSize"), StringComparison.Ordinal);

    private OaiInvoiceEvent Entry(OaiInvoice row, string source, string? message, DateTime? occurredAt) => new()
    {
        InvoiceId = row.Id,
        Source = source,
        State = row.State,
        ExternalStatus = row.ExternalStatus,
        Message = OaiText.Cut(message, 2000),
        OccurredAt = occurredAt ?? clock.UtcNow,
    };

    private async Task<(OaiInvoice Row, bool IsNew)> UpsertCoreAsync(string country, JsonObject answer, string source, CancellationToken cancellationToken)
    {
        var remoteId = OaiText.Cut(OaiRemoteValues.Text(answer, "id"), 80);
        OaiInvoice? row = null;
        if (remoteId is not null)
        {
            var company = store.CompanyId;
            var found = await invoices.ListAsync(i => i.CompanyId == company && i.Country == country && i.RemoteId == remoteId, cancellationToken).ConfigureAwait(false);
            row = found.Count > 0 ? await invoices.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) : null;
        }

        var isNew = row is null;
        row ??= new OaiInvoice
        {
            Country = country,
            Direction = OaiText.Cut(OaiRemoteValues.Text(answer, "direction"), 10) ?? Incoming,
            State = OaiInvoiceStates.FromRemote(OaiText.Read(answer, "state")) ?? OaiInvoiceStates.New,
        };
        if (isNew)
        {
            await invoices.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        await ApplyAndRecordAsync(row, answer, source, cancellationToken).ConfigureAwait(false);
        return (row, isNew);
    }

    private async Task ApplyAndRecordCoreAsync(OaiInvoice row, JsonObject answer, string source, CancellationToken cancellationToken)
    {
        var before = (row.State, row.ExternalStatus);
        Apply(row, answer, clock.UtcNow);
        if (before == (row.State, row.ExternalStatus))
        {
            return;
        }

        var details = answer["details"] as JsonObject;
        var entry = Entry(row, source, OaiRemoteValues.Text(details, "sdi_message"), OaiRemoteValues.Instant(OaiText.Read(details, "sdi_update_date")));
        entry.PayloadJson = OaiRedactor.Redact(answer)?.ToJsonString();
        await events.AddAsync(entry, cancellationToken).ConfigureAwait(false);
    }

    private async Task<OaiInvoiceDto> DetailCoreAsync(OaiInvoice row, CancellationToken cancellationToken) =>
        mapper.Map<OaiInvoiceDto>(row) with { Events = await TimelineAsync(row.Id, cancellationToken).ConfigureAwait(false) };
}
