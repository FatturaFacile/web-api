// <copyright file="AuditEntryPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Application.Iam.Policies;
using FatturaFacile.Domain.AuditLedger;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Turns the rows of the ledger into the entries the API presents: the actor is resolved to a readable name (an actor that cannot be
/// resolved any more is shown as erased), the changes are read back, and the context gets the channel, the request id, the address
/// and the user agent.
/// </summary>
/// <param name="directory">The directory of the users.</param>
public sealed class AuditEntryPresenter(IMfaDirectory directory)
{
    /// <summary>
    /// The label of an actor that was erased.
    /// </summary>
    public const string ErasedLabel = "[erased subject]";

    /// <summary>
    /// Lists the names of the changed fields of an entry.
    /// </summary>
    /// <param name="changes">The changes document.</param>
    /// <returns>The field names, without duplicates.</returns>
    public static IReadOnlyList<string> ChangedFields(JsonNode changes)
    {
        ArgumentNullException.ThrowIfNull(changes);
        var names = new List<string>();
        foreach (var side in new[] { "old", "new" })
        {
            if (changes[side] is JsonObject values)
            {
                names.AddRange(values.Select(p => p.Key));
            }
        }

        return [.. names.Distinct(StringComparer.Ordinal)];
    }

    /// <summary>
    /// Presents rows.
    /// </summary>
    /// <param name="rows">The rows.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The entries, in the order of the rows.</returns>
    public Task<IReadOnlyList<AuditEntryDto>> PresentAsync(IReadOnlyList<IAuditLedgerRow> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return PresentCoreAsync(rows, cancellationToken);
    }

    private static JsonNode ChangesOf(IAuditLedgerRow row)
    {
        var stored = AuditCanonicalJson.Parse(row.ChangesJson) as JsonObject;
        return new JsonObject
        {
            ["old"] = stored?["old"] is JsonObject before ? before.DeepClone() : new JsonObject(),
            ["new"] = stored?["new"] is JsonObject after ? after.DeepClone() : new JsonObject(),
        };
    }

    private static JsonObject ContextOf(IAuditLedgerRow row)
    {
        var context = AuditCanonicalJson.Parse(row.ContextJson) as JsonObject ?? [];
        context["channel"] ??= row.Channel;
        context["request_id"] ??= row.RequestId;
        context["ip_address"] = row.IpAddress;
        context["user_agent"] = row.UserAgent;
        return context;
    }

    private static string? Resolve(Guid? userId, string? reference, Dictionary<Guid, string> names)
    {
        var resolved = userId is { } id ? names.GetValueOrDefault(id, ErasedLabel) : null;
        return reference is not null ? ErasedLabel : resolved;
    }

    private static AuditEntryDto Present(IAuditLedgerRow row, Dictionary<Guid, string> names) =>
        new(
            row.EntryId,
            row.Sequence,
            AuditCanonicalJson.Timestamp(row.EventTimestamp),
            row.TenantId ?? Guid.Empty,
            row.CompanyId,
            row.Category ?? AuditCategories.Infer(row.Action, row.ModuleCode),
            row.ModuleCode,
            row.Action,
            row.ResourceType,
            row.ResourceId,
            AuditActorTypes.FromStored(row.ActorType),
            row.ActorRef,
            Resolve(row.ActorUserId, row.ActorRef, names),
            row.ImpersonatorRef,
            row.ImpersonatorRef is null ? null : ErasedLabel,
            ChangesOf(row),
            ContextOf(row),
            row.PreviousHash,
            row.RecordHash,
            row.KeyVersion == 0 ? null : row.KeyVersion,
            row.HashVersion);

    private async Task<IReadOnlyList<AuditEntryDto>> PresentCoreAsync(IReadOnlyList<IAuditLedgerRow> rows, CancellationToken cancellationToken)
    {
        var names = await NamesAsync(rows, cancellationToken).ConfigureAwait(false);
        return [.. rows.Select(row => Present(row, names))];
    }

    private async Task<Dictionary<Guid, string>> NamesAsync(IReadOnlyList<IAuditLedgerRow> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Where(r => r.ActorRef is null && r.ActorUserId is not null).Select(r => r.ActorUserId!.Value).Distinct().ToList();
        if (ids.Count == 0)
        {
            return [];
        }

        var accounts = await directory.ListAsync(ids, cancellationToken).ConfigureAwait(false);
        return accounts.ToDictionary(a => a.Id, a => a.Name);
    }
}
