// <copyright file="CreateAuditExportCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.AuditLedger.Common;
using FatturaFacile.Domain.AuditLedger;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.AuditLedger.Exports;

/// <summary>
/// Handles <see cref="CreateAuditExportCommand"/>: records the export (or returns the first one of the same idempotency key), writes
/// an "AUDIT_EXPORT_REQUESTED" entry to the ledger, builds the signed package and stores it. The package is built within the
/// request; an export that cannot be built is stored as failed and can be read from its status.
/// </summary>
/// <param name="exports">The exports.</param>
/// <param name="entries">The ledger repository.</param>
/// <param name="executor">The query executor.</param>
/// <param name="presenter">The presenter of the entries.</param>
/// <param name="reader">The reader of the chain.</param>
/// <param name="verifier">The verifier.</param>
/// <param name="keyring">The keys.</param>
/// <param name="store">The package store.</param>
/// <param name="ledger">The audit ledger.</param>
/// <param name="tenantProvider">The tenant scope.</param>
/// <param name="currentUser">The current user.</param>
/// <param name="clock">The clock.</param>
/// <param name="mapper">The mapper.</param>
public sealed class CreateAuditExportCommandHandler(
    IRepository<AuditExport> exports,
    IRepository<AuditLedgerEntry> entries,
    IQueryExecutor executor,
    AuditEntryPresenter presenter,
    AuditChainReader reader,
    AuditChainVerifier verifier,
    IAuditKeyring keyring,
    IAuditPackageStore store,
    IAuditLedger ledger,
    ITenantProvider tenantProvider,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IMapper mapper)
    : IRequestHandler<CreateAuditExportCommand, CreateAuditExportResult>
{
    /// <summary>
    /// The most entries a package holds; a larger window is refused as failed and has to be narrowed.
    /// </summary>
    public const int MaxEntries = 100_000;

    /// <inheritdoc/>
    public Task<CreateAuditExportResult> Handle(CreateAuditExportCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<CreateAuditExportResult> HandleCoreAsync(CreateAuditExportCommand request, CancellationToken cancellationToken)
    {
        var tenantId = tenantProvider.TenantId ?? throw new InvalidOperationException("The audit ledger needs a tenant.");
        var key = string.IsNullOrWhiteSpace(request.IdempotencyKey) ? null : request.IdempotencyKey.Trim();
        if (key is not null)
        {
            var existing = await executor.ToListAsync(exports.Query().Where(e => e.TenantId == tenantId && e.IdempotencyKey == key).Take(1), cancellationToken).ConfigureAwait(false);
            if (existing.Count > 0)
            {
                return new CreateAuditExportResult(mapper.Map<AuditExportDto>(existing[0]), Created: false);
            }
        }

        _ = AuditFilterInput.TryParseDay(request.Filters.From, out var from);
        _ = AuditFilterInput.TryParseDay(request.Filters.To, out var to);
        var filters = request.Filters.Present();
        var export = AuditExport.Queue(tenantId, currentUser.UserId, key, from, to, filters.Count == 0 ? null : JsonSerializer.Serialize(filters), clock.UtcNow);
        await exports.AddAsync(export, cancellationToken).ConfigureAwait(false);
        await ledger.AppendAsync(
            new AppendAuditEntry(
                AuditLedgerModule.LedgerModuleCode,
                "AUDIT_EXPORT_REQUESTED",
                "AuditExport",
                export.Id.ToString("D"),
                After: new Dictionary<string, object?>(StringComparer.Ordinal)
                {
                    ["from"] = AuditExportFinder.Day(from),
                    ["to"] = AuditExportFinder.Day(to),
                    ["filters"] = filters.Keys.Order(StringComparer.Ordinal).ToList(),
                },
                Category: AuditCategories.Access),
            cancellationToken).ConfigureAwait(false);

        export.Start();
        try
        {
            await BuildAsync(export, request.Filters, tenantId, cancellationToken).ConfigureAwait(false);
        }
        catch (Exception exception) when (exception is InvalidOperationException or IOException or UnauthorizedAccessException)
        {
            export.Fail(exception.Message, clock.UtcNow);
        }

        return new CreateAuditExportResult(mapper.Map<AuditExportDto>(export), Created: true);
    }

    private async Task BuildAsync(AuditExport package, AuditFilterInput criteria, Guid tenantId, CancellationToken cancellationToken)
    {
        var rows = await executor.ToListAsync(criteria.ApplyTo(entries.Query().Where(e => e.TenantId == tenantId)).OrderBy(e => e.Sequence).Take(MaxEntries + 1), cancellationToken).ConfigureAwait(false);
        if (rows.Count > MaxEntries)
        {
            throw new InvalidOperationException($"The export exceeds {MaxEntries.ToString(CultureInfo.InvariantCulture)} entries: narrow the window or the filters.");
        }

        var presented = await presenter.PresentAsync([.. rows], cancellationToken).ConfigureAwait(false);
        long? fromSequence = rows.Count == 0 ? null : rows[0].Sequence;
        long? toSequence = rows.Count == 0 ? null : rows[^1].Sequence;
        var outcome = AuditIntegrityRun.OutcomeValid;
        if (fromSequence is { } first && toSequence is { } last)
        {
            var result = await verifier.VerifyAsync(reader.EntriesAsync(tenantId, restoreId: null, first, last, cancellationToken), new Dictionary<long, string>(), cancellationToken, firstSequence: first).ConfigureAwait(false);
            outcome = result.Outcome;
        }

        var keyVersion = keyring.ActiveVersion;
        var manifest = new JsonObject
        {
            ["export_id"] = package.Id.ToString("D"),
            ["tenant_id"] = tenantId.ToString("D"),
            ["generated_at"] = AuditCanonicalJson.Iso(clock.UtcNow),
            ["from"] = AuditExportFinder.Day(package.FromDate),
            ["to"] = AuditExportFinder.Day(package.ToDate),
            ["filters"] = JsonSerializer.SerializeToNode(criteria.Present()),
            ["entries_count"] = rows.Count,
            ["from_sequence"] = fromSequence,
            ["to_sequence"] = toSequence,
            ["start_hash"] = rows.Count == 0 ? null : rows[0].PreviousHash,
            ["end_hash"] = rows.Count == 0 ? null : rows[^1].RecordHash,
            ["verification_outcome"] = outcome,
            ["key_version"] = keyVersion,
        };
        var zip = AuditPackageBuilder.Build(manifest, presented);
        var path = $"{tenantId:N}/{package.Id:N}.zip";
        await store.SaveAsync(path, zip, cancellationToken).ConfigureAwait(false);
        var sha256 = Convert.ToHexStringLower(SHA256.HashData(zip));
        var signature = "v" + keyVersion.ToString(CultureInfo.InvariantCulture) + ":" + keyring.Sign(tenantId, keyVersion, sha256);
        package.Complete(
            new AuditPackageResult(
                path,
                sha256,
                signature,
                rows.Count,
                fromSequence,
                toSequence,
                rows.Count == 0 ? null : rows[0].PreviousHash,
                rows.Count == 0 ? null : rows[^1].RecordHash,
                outcome),
            clock.UtcNow);
    }
}
