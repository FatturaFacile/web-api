// <copyright file="EvidenceVault.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Quality.Common;
using FatturaFacile.Application.Quality.Nonconformities;
using FatturaFacile.Domain.Quality;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Quality.Evidence;

/// <summary>Stores, describes and finds the evidence.</summary>
/// <param name="records">The evidence.</param>
/// <param name="store">The files.</param>
/// <param name="journal">The history and the audit ledger.</param>
/// <param name="tenants">The tenant.</param>
/// <param name="currentUser">The user.</param>
/// <param name="mapper">The mapper.</param>
public sealed class EvidenceVault(
    IRepository<QualityEvidence> records,
    IQualityEvidenceStore store,
    NonconformityJournal journal,
    ITenantProvider tenants,
    ICurrentUserService currentUser,
    IMapper mapper)
{
    /// <summary>Finds an evidence.</summary>
    /// <param name="id">The evidence.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stored evidence.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The evidence does not exist.</exception>
    public async Task<QualityEvidence> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await records.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw QualityErrors.EvidenceNotFound();

    /// <summary>Reads the evidence of a non-conformity, the latest first.</summary>
    /// <param name="nonconformityId">The non-conformity.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evidence.</returns>
    public async Task<IReadOnlyList<QualityEvidence>> OfAsync(Guid nonconformityId, CancellationToken cancellationToken)
    {
        var found = await records.ListAsync(e => e.NonconformityId == nonconformityId, cancellationToken).ConfigureAwait(false);
        return [.. found.OrderByDescending(e => e.CreatedAt).ThenByDescending(e => e.Id)];
    }

    /// <summary>Describes an evidence.</summary>
    /// <param name="evidence">The evidence.</param>
    /// <returns>The description.</returns>
    public EvidenceDto Describe(QualityEvidence evidence) => mapper.Map<EvidenceDto>(evidence);

    /// <summary>Writes a validated file and adds its row, without saving.</summary>
    /// <param name="file">The file.</param>
    /// <param name="caption">The caption.</param>
    /// <param name="record">The non-conformity, if any.</param>
    /// <param name="actionId">The action, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The evidence.</returns>
    public Task<QualityEvidence> AttachAsync(EvidenceFile file, string? caption, QualityNonconformity? record, Guid? actionId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(file);
        return AttachCoreAsync(file, caption, record, actionId, cancellationToken);
    }

    private async Task<QualityEvidence> AttachCoreAsync(EvidenceFile file, string? caption, QualityNonconformity? record, Guid? actionId, CancellationToken cancellationToken)
    {
        var mimeType = EvidenceFormats.MimeTypeOf(file.FileName)!;
        var tenant = tenants.TenantId?.ToString("N") ?? "shared";
        var path = $"{tenant}/{Guid.CreateVersion7():N}.{EvidenceFormats.Extension(file.FileName)}";
        await store.SaveAsync(path, file.Content, cancellationToken).ConfigureAwait(false);

        var evidence = new QualityEvidence
        {
            NonconformityId = record?.Id,
            CapaActionId = actionId,
            Kind = mimeType.StartsWith("image/", StringComparison.Ordinal) ? QualityVocabulary.Photo : QualityVocabulary.Document,
            Path = path,
            OriginalName = EvidenceFormats.SafeName(file.FileName),
            MimeType = mimeType,
            SizeBytes = file.Content.Length,
            Caption = string.IsNullOrWhiteSpace(caption) ? null : caption,
            UploadedBy = currentUser.UserId,
        };
        await records.AddAsync(evidence, cancellationToken).ConfigureAwait(false);

        var details = new Dictionary<string, object?>(StringComparer.Ordinal) { ["kind"] = evidence.Kind, ["size"] = evidence.SizeBytes };
        await journal.AuditAsync("QMS_EVIDENCE_ADDED", nameof(QualityEvidence), evidence.Id, details, cancellationToken).ConfigureAwait(false);
        if (record is not null)
        {
            var payload = new Dictionary<string, object?>(StringComparer.Ordinal) { ["evidence_id"] = evidence.Id, ["kind"] = evidence.Kind };
            if (actionId is { } action)
            {
                payload["capa_action_id"] = action;
            }

            await journal.LogAsync(record, "evidence_added", payload, from: null, to: null, cancellationToken).ConfigureAwait(false);
        }

        return evidence;
    }
}
