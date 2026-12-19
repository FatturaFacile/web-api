// <copyright file="DmsDocumentPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.DocumentManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DocumentManagement;

/// <summary>Builds the views of documents.</summary>
/// <param name="folders">The folders.</param>
/// <param name="versions">The versions.</param>
/// <param name="links">The links.</param>
/// <param name="ocrJobs">The OCR jobs.</param>
/// <param name="documentTags">The tags put on documents.</param>
/// <param name="tags">The tags.</param>
/// <param name="targets">The records a document can be linked to.</param>
/// <param name="mapper">The mapper.</param>
/// <param name="clock">The clock.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one presenter, injected.")]
public sealed class DmsDocumentPresenter(
    IRepository<DmsFolder> folders,
    IRepository<DmsDocumentVersion> versions,
    IRepository<DmsDocumentLink> links,
    IRepository<DmsOcrJob> ocrJobs,
    IRepository<DmsDocumentTag> documentTags,
    IRepository<DmsTag> tags,
    DmsLinkTargets targets,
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

    private static List<DmsTag> TagsOf(Guid documentId, IReadOnlyList<DmsDocumentTag> rows, Dictionary<Guid, DmsTag> byId) =>
        [.. rows.Where(r => r.DocumentId == documentId && byId.ContainsKey(r.TagId)).Select(r => byId[r.TagId]).OrderBy(t => t.Name, StringComparer.OrdinalIgnoreCase).ThenBy(t => t.Id)];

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
        var linkRows = await links.ListAsync(l => ids.Contains(l.DocumentId), cancellationToken).ConfigureAwait(false);
        var jobRows = await ocrJobs.ListAsync(j => ids.Contains(j.DocumentId), cancellationToken).ConfigureAwait(false);
        var tagRows = await documentTags.ListAsync(t => ids.Contains(t.DocumentId), cancellationToken).ConfigureAwait(false);
        var tagIds = tagRows.Select(t => t.TagId).Distinct().ToArray();
        var tagsById = tagIds.Length == 0 ? [] : (await tags.ListAsync(t => tagIds.Contains(t.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(t => t.Id);
        var statuses = jobRows.GroupBy(j => j.DocumentVersionId).ToDictionary(g => g.Key, g => g.First().Status);
        var now = clock.UtcNow;
        var result = new List<DmsDocumentDto>(documents.Count);
        foreach (var document in documents)
        {
            var own = linkRows.Where(l => l.DocumentId == document.Id).OrderBy(l => l.CreatedAt).ToList();
            var labels = withVersions ? await LabelsAsync(own, cancellationToken).ConfigureAwait(false) : null;
            result.Add(Present(document, new DmsPresentation(names, [.. rows.Where(v => v.DocumentId == document.Id)], own, labels, statuses, TagsOf(document.Id, tagRows, tagsById)), withVersions, now));
        }

        return result;
    }

    private async Task<IReadOnlyList<string>> LabelsAsync(List<DmsDocumentLink> own, CancellationToken cancellationToken)
    {
        var labels = new List<string>(own.Count);
        foreach (var link in own)
        {
            labels.Add(await targets.FindLabelAsync(link.LinkableType, link.LinkableId, cancellationToken).ConfigureAwait(false) ?? link.LinkableType);
        }

        return labels;
    }

    private DmsDocumentVersionDto MapVersion(DmsDocumentVersion version, Dictionary<Guid, string> statuses) =>
        mapper.Map<DmsDocumentVersionDto>(version) with { CaptureMetadata = ReadCapture(version), OcrStatus = statuses.GetValueOrDefault(version.Id) };

    private DmsDocumentDto Present(DmsDocument document, DmsPresentation data, bool withVersions, DateTime now)
    {
        var (names, own, ownLinks, labels, statuses, documentTagList) = data;
        var latest = own.FirstOrDefault(v => v.VersionNumber == document.CurrentVersion);
        return mapper.Map<DmsDocumentDto>(document) with
        {
            FolderName = document.FolderId is { } folder ? names.GetValueOrDefault(folder) : null,
            AccessRoles = DmsJson.ReadRoles(document.AccessRolesJson),
            Metadata = ReadMetadata(document.MetadataJson),
            IsCheckedOut = document.CheckedOutBy is not null && (document.LockExpiresAt is null || document.LockExpiresAt > now),
            Tags = [.. documentTagList.Select(t => new DmsTagDto(t.Id.ToString("D"), t.Name))],
            Links = [.. ownLinks.Select(l => new DmsLinkDto(l.Id.ToString("D"), l.LinkableType, l.LinkableId.ToString("D")))],
            LinkLabels = labels,
            LatestVersion = latest is null ? null : MapVersion(latest, statuses),
            Versions = withVersions
                ? [.. own.OrderByDescending(v => v.VersionNumber).Select(v => MapVersion(v, statuses))]
                : null,
        };
    }
}
