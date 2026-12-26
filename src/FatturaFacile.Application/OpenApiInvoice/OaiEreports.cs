// <copyright file="OaiEreports.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The French reporting rows of the active company.</summary>
/// <param name="reports">The rows.</param>
/// <param name="store">The rows of the company.</param>
public sealed class OaiEreports(IRepository<OaiEreport> reports, OaiStore store)
{
    /// <summary>Applies an answer of the service. A member left out keeps the stored value; errors are replaced.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The record as the service describes it.</param>
    /// <param name="syncedAt">The instant of the answer.</param>
    public static void Apply(OaiEreport row, JsonObject answer, DateTime syncedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        row.RemoteId = OaiText.Cut(OaiText.Read(answer, "id"), 100) ?? row.RemoteId;
        row.FiscalId = OaiText.Cut(OaiText.Read(answer, "fiscal_id"), 40) ?? row.FiscalId;
        row.TypeCode = OaiText.Cut(OaiText.Read(answer, "type_code"), 4) ?? row.TypeCode;
        row.DocumentId = OaiText.Cut(OaiText.Read(answer, "document_id"), 80) ?? row.DocumentId;
        row.State = OaiText.Cut(OaiText.Read(answer, "state") ?? OaiText.Read(answer, "status"), 30) ?? row.State;
        row.PayloadJson = answer.Count > 0 ? answer.ToJsonString() : row.PayloadJson;
        row.ErrorCode = OaiText.Cut(OaiText.Read(answer, "error_code"), 60);
        row.ErrorMessage = OaiText.Cut(OaiText.Read(answer, "error_message"), 2000);
        row.LastSyncedAt = syncedAt;
    }

    /// <summary>Gets a row of the company.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked row.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The company has no such report.</exception>
    public async Task<OaiEreport> RequireAsync(Guid id, CancellationToken cancellationToken)
    {
        var company = store.CompanyId;
        var row = await reports.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == company ? row : throw OaiErrors.EreportNotFound();
    }

    /// <summary>Gets the tracked row with a kind and remote identifier, adding it (saved with the unit of work) when unknown.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="remoteId">The identifier at the service; a new row is added when there is none.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public Task<OaiEreport> FindOrAddAsync(string kind, string? remoteId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(kind);
        return FindOrAddCoreAsync(OaiText.Cut(kind, 24)!, OaiText.Cut(remoteId, 100), cancellationToken);
    }

    private async Task<OaiEreport> FindOrAddCoreAsync(string kind, string? remoteId, CancellationToken cancellationToken)
    {
        if (!string.IsNullOrEmpty(remoteId))
        {
            var company = store.CompanyId;
            var found = await reports.ListAsync(r => r.CompanyId == company && r.Kind == kind && r.RemoteId == remoteId, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0 && await reports.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) is { } known)
            {
                return known;
            }
        }

        var row = new OaiEreport { Kind = kind, RemoteId = string.IsNullOrEmpty(remoteId) ? null : remoteId };
        await reports.AddAsync(row, cancellationToken).ConfigureAwait(false);
        return row;
    }
}
