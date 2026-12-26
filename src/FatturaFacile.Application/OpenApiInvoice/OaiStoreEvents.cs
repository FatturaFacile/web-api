// <copyright file="OaiStoreEvents.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The journal of store actions of the active company.</summary>
/// <param name="events">The journal.</param>
/// <param name="store">The rows of the company.</param>
public sealed class OaiStoreEvents(IRepository<OaiStoreEvent> events, OaiStore store)
{
    /// <summary>Applies an event of the service to a row. A member left out keeps the stored value.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The event as the service describes it.</param>
    /// <param name="now">The instant used when a new row has none.</param>
    public static void Apply(OaiStoreEvent row, JsonObject answer, DateTime now)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        row.FiscalId = OaiText.Cut(OaiText.Read(answer, "fiscal_id"), 40) ?? row.FiscalId;
        row.StoreId = OaiText.Cut(OaiText.Read(answer, "store_id"), 80) ?? row.StoreId;
        row.PemSerial = OaiText.Cut(OaiText.Read(answer, "pem_serial"), 80) ?? row.PemSerial;
        row.Action = OaiText.Cut(OaiText.Read(answer, "action"), 40) ?? row.Action;
        row.RequestDataJson = (answer["request_data"] as JsonObject)?.ToJsonString() ?? row.RequestDataJson;
        row.ResponseJson = (answer["response"] as JsonObject)?.ToJsonString() ?? row.ResponseJson;
        const DateTimeStyles styles = DateTimeStyles.AdjustToUniversal | DateTimeStyles.AssumeUniversal;
        if (DateTime.TryParse(OaiText.Read(answer, "created_at"), CultureInfo.InvariantCulture, styles, out var occurred))
        {
            row.OccurredAt = occurred;
        }
        else if (row.OccurredAt == default)
        {
            row.OccurredAt = now;
        }
    }

    /// <summary>Gets an event of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The event.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The company has no such event.</exception>
    public async Task<OaiStoreEvent> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var row = await events.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == company ? row : throw OaiErrors.StoreEventNotFound();
    }

    /// <summary>Gets the tracked event with a remote identifier, adding it (saved with the unit of work) when unknown.</summary>
    /// <param name="remoteId">The identifier at the service; a new row is added when there is none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public async Task<OaiStoreEvent> FindOrAddAsync(string? remoteId, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(remoteId))
        {
            var company = store.CompanyId;
            var found = await events.ListAsync(e => e.CompanyId == company && e.RemoteId == remoteId, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0 && await events.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) is { } known)
            {
                return known;
            }
        }

        var row = new OaiStoreEvent { RemoteId = string.IsNullOrEmpty(remoteId) ? null : remoteId };
        await events.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return row;
    }
}
