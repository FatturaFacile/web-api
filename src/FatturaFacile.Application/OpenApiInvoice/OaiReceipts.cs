// <copyright file="OaiReceipts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.OpenApiInvoice;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The receipts and e-receipts of the active company.</summary>
/// <param name="receipts">The rows.</param>
/// <param name="store">The rows of the company.</param>
/// <param name="gateway">The client.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class OaiReceipts(IRepository<OaiReceipt> receipts, OaiStore store, OaiGatewayClient gateway, IDateTimeProvider clock, IUnitOfWork unitOfWork)
{
    /// <summary>Applies an answer of the service. A member left out keeps the stored value; errors are replaced.</summary>
    /// <param name="row">The row.</param>
    /// <param name="answer">The document as the service describes it.</param>
    /// <param name="syncedAt">The instant of the answer.</param>
    public static void Apply(OaiReceipt row, JsonObject answer, DateTime syncedAt)
    {
        ArgumentNullException.ThrowIfNull(row);
        ArgumentNullException.ThrowIfNull(answer);
        row.RemoteId = OaiText.Cut(OaiRemoteValues.Text(answer, "id"), 80) ?? row.RemoteId;
        row.FiscalId = OaiText.Cut(OaiRemoteValues.Text(answer, "fiscal_id"), 40) ?? row.FiscalId;
        row.Type = OaiText.Cut(OaiRemoteValues.Text(answer, "type"), 10) ?? row.Type;
        row.Status = OaiText.Cut(OaiRemoteValues.Text(answer, "status"), 20) ?? row.Status;
        row.DocumentNumber = OaiText.Cut(OaiRemoteValues.Text(answer, "document_number"), 60) ?? row.DocumentNumber;
        row.DocumentDate = OaiRemoteValues.Instant(OaiText.Read(answer, "document_date")) ?? row.DocumentDate;
        row.TotalAmount = OaiRemoteValues.Amount(answer, "total_amount") ?? row.TotalAmount;
        row.ParentReceiptId = OaiText.Cut(OaiRemoteValues.Text(answer, "parent_receipt_id"), 80) ?? row.ParentReceiptId;
        row.StoreId = OaiText.Cut(OaiRemoteValues.Text(answer, "store_id"), 80) ?? row.StoreId;
        row.CrId = OaiText.Cut(OaiRemoteValues.Text(answer, "cr_id"), 80) ?? row.CrId;
        row.CashierId = OaiText.Cut(OaiRemoteValues.Text(answer, "cashier_id"), 80) ?? row.CashierId;
        row.IsVoidable = OaiText.ReadBool(answer, "is_voidable") ?? row.IsVoidable;
        row.IsReturnable = OaiText.ReadBool(answer, "is_returnable") ?? row.IsReturnable;
        if (answer["items"] is JsonArray items)
        {
            row.ItemsJson = new JsonArray([.. items.OfType<JsonObject>().Select(i => i.DeepClone())]).ToJsonString();
        }

        row.PayloadJson = Merge(row.PayloadJson, answer);
        row.ErrorCode = OaiText.Cut(OaiRemoteValues.Text(answer, "error_code"), 60);
        row.ErrorMessage = OaiText.Cut(OaiRemoteValues.Text(answer, "error_message"), 2000);
        row.LastSyncedAt = syncedAt;
    }

    /// <summary>Gets the identifier of a receipt at the service.</summary>
    /// <param name="row">The receipt.</param>
    /// <returns>The identifier.</returns>
    /// <exception cref="OaiException">The receipt has none (409).</exception>
    public static string RemoteId(OaiReceipt row)
    {
        ArgumentNullException.ThrowIfNull(row);
        return row.RemoteId ?? throw OaiErrors.ReceiptNotTransmitted();
    }

    /// <summary>Fills the identifiers an answer leaves out.</summary>
    /// <param name="answer">The answer.</param>
    /// <param name="fiscalId">The known fiscal identifier.</param>
    /// <param name="remoteId">The known identifier at the service.</param>
    /// <returns>The same object.</returns>
    public static JsonObject WithDefaults(JsonObject answer, string? fiscalId, string? remoteId)
    {
        ArgumentNullException.ThrowIfNull(answer);
        if (OaiRemoteValues.Text(answer, "fiscal_id") is null && !string.IsNullOrEmpty(fiscalId))
        {
            answer["fiscal_id"] = fiscalId;
        }

        if (OaiRemoteValues.Text(answer, "id") is null && !string.IsNullOrEmpty(remoteId))
        {
            answer["id"] = remoteId;
        }

        return answer;
    }

    /// <summary>Gets a receipt of the company and kind.</summary>
    /// <param name="segment">The URL segment of the kind.</param>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked receipt.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The company has no such receipt of this kind.</exception>
    public async Task<OaiReceipt> RequireAsync(string segment, Guid id, CancellationToken cancellationToken)
    {
        var kind = OaiReceiptKinds.FromSegment(segment) ?? throw OaiErrors.ReceiptNotFound();
        var company = store.CompanyId;
        var row = await receipts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return row is { IsDeleted: false } && row.CompanyId == company && string.Equals(row.Kind, kind, StringComparison.Ordinal)
            ? row
            : throw OaiErrors.ReceiptNotFound();
    }

    /// <summary>Gets the tracked receipt with a kind and remote identifier, or a new one that was not added yet.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="remoteId">The identifier at the service.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row and whether it is new.</returns>
    public async Task<(OaiReceipt Row, bool IsNew)> FindOrNewAsync(string kind, string? remoteId, CancellationToken cancellationToken)
    {
        var cut = OaiText.Cut(remoteId, 80);
        if (!string.IsNullOrEmpty(cut))
        {
            var company = store.CompanyId;
            var found = await receipts.ListAsync(r => r.CompanyId == company && r.Kind == kind && r.RemoteId == cut, cancellationToken).ConfigureAwait(false);
            if (found.Count > 0 && await receipts.GetByIdAsync(found[0].Id, cancellationToken).ConfigureAwait(false) is { } known)
            {
                return (known, false);
            }
        }

        return (new OaiReceipt { Kind = kind }, true);
    }

    /// <summary>Creates or updates the receipt of an answer; saved with the unit of work.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="answer">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row and whether it was added.</returns>
    public async Task<(OaiReceipt Row, bool IsNew)> UpsertAsync(string kind, JsonObject answer, CancellationToken cancellationToken)
    {
        var (row, isNew) = await FindOrNewAsync(kind, OaiRemoteValues.Text(answer, "id"), cancellationToken).ConfigureAwait(false);
        Apply(row, answer, clock.UtcNow);
        if (isNew)
        {
            await receipts.AddAsync(row, cancellationToken).ConfigureAwait(false);
        }

        return (row, isNew);
    }

    /// <summary>Opens the connection of the company.</summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The target.</returns>
    public async Task<OaiGatewayTarget> OpenAsync(CancellationToken cancellationToken) =>
        gateway.Open(await store.CurrentOrCreateAsync(cancellationToken).ConfigureAwait(false));

    /// <summary>Reads a receipt again from the service and saves it.</summary>
    /// <param name="row">The receipt.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The row.</returns>
    public Task<OaiReceipt> RefreshAsync(OaiReceipt row, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(row);
        return RefreshCoreAsync(row, cancellationToken);
    }

    /// <summary>
    /// Saves the answer to a return or a void. The service may answer with another document than the sale: then the sale is
    /// read again, and the answered document is returned when that fails.
    /// </summary>
    /// <param name="sale">The receipt the call was about.</param>
    /// <param name="answer">The answer.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The receipt to show.</returns>
    public Task<OaiReceipt> SaveChangeAsync(OaiReceipt sale, JsonObject answer, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sale);
        return SaveChangeCoreAsync(sale, answer, cancellationToken);
    }

    /// <summary>Keeps the stored answer complete: a list row carries only part of the document.</summary>
    /// <param name="stored">The stored answer.</param>
    /// <param name="answer">The new answer.</param>
    /// <returns>The answer to store.</returns>
    private static string? Merge(string? stored, JsonObject answer)
    {
        if (answer.Count == 0)
        {
            return stored;
        }

        if (stored is not null && JsonNode.Parse(stored) is JsonObject known && answer.Count < known.Count)
        {
            foreach (var (name, value) in answer)
            {
                known[name] = value?.DeepClone();
            }

            return known.ToJsonString();
        }

        return answer.ToJsonString();
    }

    private async Task<OaiReceipt> RefreshCoreAsync(OaiReceipt row, CancellationToken cancellationToken)
    {
        var target = await OpenAsync(cancellationToken).ConfigureAwait(false);
        var reply = await gateway.SendAsync(target, OaiGatewayRequest.GetReceipt(row.Kind, RemoteId(row)), cancellationToken).ConfigureAwait(false);
        var answer = WithDefaults(reply.Record, row.FiscalId, row.RemoteId);
        var (result, _) = await UpsertAsync(row.Kind, answer, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return result;
    }

    private async Task<OaiReceipt> SaveChangeCoreAsync(OaiReceipt sale, JsonObject answer, CancellationToken cancellationToken)
    {
        // An answer without identifier cannot be matched: only the sale is read again.
        var result = sale;
        if (OaiRemoteValues.Text(answer, "id") is not null)
        {
            (result, _) = await UpsertAsync(sale.Kind, answer, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
            if (result.Id == sale.Id)
            {
                return result;
            }
        }

        try
        {
            return await RefreshAsync(sale, cancellationToken).ConfigureAwait(false);
        }
        catch (OaiException)
        {
            return result;
        }
    }
}
