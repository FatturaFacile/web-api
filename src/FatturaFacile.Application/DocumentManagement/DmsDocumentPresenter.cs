// <copyright file="DmsDocumentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Builds the views of documents.</summary>
/// <param name="folders">The folders.</param>
/// <param name="versions">The versions.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
public sealed class DmsDocumentPresenter(
    IRepository<DmsFolder> folders,
    IRepository<DmsDocumentVersion> versions,
    IMapper mapper,
    IDateTimeProvider clock)
{
    /// <summary>Presents documents with their folder and current version; with <paramref name="withVersions"/> also every version.</summary>
    /// <param name="documents">The documents.</param>
    /// <param name="withVersions">True to list every version.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents, in the same order.</returns>
    public Task<IReadOnlyList<DmsDocumentDto>> PresentAsync(IReadOnlyList<DmsDocument> documents, bool withVersions, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        return PresentCoreAsync(documents, withVersions, cancellationToken);
    }

    /// <summary>Presents one document with every version.</summary>
    /// <param name="document">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The view of the document.</returns>
    public async Task<DmsDocumentDto> PresentOneAsync(DmsDocument document, CancellationToken cancellationToken) =>
        (await PresentAsync([document], withVersions: true, cancellationToken).ConfigureAwait(false))[0];

    private static JsonNode ReadMetadata(string json)
    {
        try
        {
            return JsonNode.Parse(json) ?? new JsonObject();
        }
        catch (System.Text.Json.JsonException)
        {
            return new JsonObject();
        }
    }

    private static JsonNode? ReadCapture(DmsDocumentVersion version) =>
        string.IsNullOrWhiteSpace(version.CaptureMetadataJson) ? null : ReadMetadata(version.CaptureMetadataJson);

    private async Task<IReadOnlyList<DmsDocumentDto>> PresentCoreAsync(IReadOnlyList<DmsDocument> documents, bool withVersions, CancellationToken cancellationToken)
    {
        if (documents.Count == 0)
        {
            return [];
        }

        var ids = documents.Select(d => d.Id).ToArray();
        var folderIds = documents.Where(d => d.FolderId is not null).Select(d => d.FolderId!.Value).Distinct().ToArray();
        var names = folderIds.Length == 0
            ? []
            : (await folders.ListAsync(f => folderIds.Contains(f.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(f => f.Id, f => f.Name);
        var rows = await versions.ListAsync(v => ids.Contains(v.DocumentId), cancellationToken).ConfigureAwait(false);
        var now = clock.UtcNow;
        return [.. documents.Select(document => Present(document, names, [.. rows.Where(v => v.DocumentId == document.Id)], withVersions, now))];
    }

    private DmsDocumentDto Present(DmsDocument document, Dictionary<Guid, string> names, List<DmsDocumentVersion> own, bool withVersions, DateTime now)
    {
        var latest = own.FirstOrDefault(v => v.VersionNumber == document.CurrentVersion);
        return mapper.Map<DmsDocumentDto>(document) with
        {
            FolderName = document.FolderId is { } folder ? names.GetValueOrDefault(folder) : null,
            AccessRoles = DmsJson.ReadRoles(document.AccessRolesJson),
            Metadata = ReadMetadata(document.MetadataJson),
            IsCheckedOut = document.CheckedOutBy is not null && (document.LockExpiresAt is null || document.LockExpiresAt > now),
            LatestVersion = latest is null ? null : mapper.Map<DmsDocumentVersionDto>(latest) with { CaptureMetadata = ReadCapture(latest) },
            Versions = withVersions
                ? [.. own.OrderByDescending(v => v.VersionNumber).Select(v => mapper.Map<DmsDocumentVersionDto>(v) with { CaptureMetadata = ReadCapture(v) })]
                : null,
        };
    }
}
