// <copyright file="DepositPackages.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using AutoMapper;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.StatutoryFinancials;

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>Keeps the deposit package and the documents of the dossiers. Callers check the access to the dossier first.</summary>
/// <param name="packages">The packages.</param>
/// <param name="artifacts">The documents.</param>
/// <param name="files">The file store.</param>
/// <param name="mapper">The mapper.</param>
public sealed class DepositPackages(
    IRepository<StatutoryPackage> packages,
    IRepository<StatutoryArtifact> artifacts,
    IStatutoryFileStore files,
    IMapper mapper)
{
    /// <summary>Shows a package.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="package">The package.</param>
    /// <returns>The view, or <see langword="null"/>.</returns>
    public static StatutoryPackageDto? View(StatutoryDossier dossier, StatutoryPackage? package)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        if (package is null)
        {
            return null;
        }

        var current = package.XbrlArtifactId is not null && package.XbrlArtifactId == dossier.XbrlArtifactId;
        var ratios = package.RatiosGeneratedAt == dossier.GeneratedAt ? package.RatiosJson : null;
        return new StatutoryPackageDto
        {
            Id = package.Id,
            DossierId = package.DossierId,
            GeneratedXbrlInstanceFileId = current ? package.XbrlArtifactId : null,
            TebeniValidationReport = current && package.ValidationReportJson is { } report ? JsonNode.Parse(report) : null,
            ValidationStatus = current ? package.ValidationStatus : StatutoryVocabulary.ValidationNotRun,
            ManagementReportPdfAId = package.ManagementReportArtifactId,
            ShareholdersMinutesPdfAId = package.ShareholdersMinutesArtifactId,
            BoardMinutesPdfAId = package.BoardMinutesArtifactId,
            DossierPdfAId = package.DossierArtifactId,
            FinancialRatiosCrisiImpresa = ratios is null ? null : JsonNode.Parse(ratios),
            ExportedAt = current ? package.ExportedAt : null,
        };
    }

    /// <summary>Gets the package of a dossier.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The package, or <see langword="null"/>.</returns>
    public async Task<StatutoryPackage?> FindAsync(Guid dossierId, CancellationToken cancellationToken) =>
        (await packages.ListAsync(p => p.DossierId == dossierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>Gets the package of a dossier, creating it when missing; the caller saves.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The tracked package.</returns>
    public async Task<StatutoryPackage> EnsureAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var package = await FindAsync(dossierId, cancellationToken).ConfigureAwait(false);
        if (package is not null)
        {
            packages.Update(package);
            return package;
        }

        package = new StatutoryPackage { DossierId = dossierId };
        await packages.AddAsync(package, cancellationToken).ConfigureAwait(false);
        return package;
    }

    /// <summary>Stores a document; the caller saves.</summary>
    /// <param name="dossier">The dossier.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="fileName">The download name.</param>
    /// <param name="mimeType">The media type.</param>
    /// <param name="content">The bytes.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document.</returns>
    public Task<StatutoryArtifact> StoreAsync(StatutoryDossier dossier, string kind, string fileName, string mimeType, byte[] content, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(dossier);
        ArgumentNullException.ThrowIfNull(content);
        return StoreCoreAsync(dossier, kind, fileName, mimeType, content, cancellationToken);
    }

    /// <summary>Finds a document of a dossier.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="artifactId">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document found.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the dossier has no such document.</exception>
    public async Task<StatutoryArtifact> ArtifactAsync(Guid dossierId, Guid artifactId, CancellationToken cancellationToken) =>
        (await artifacts.ListAsync(a => a.Id == artifactId && a.DossierId == dossierId, cancellationToken).ConfigureAwait(false)).FirstOrDefault()
        ?? throw StatutoryErrors.ArtifactMissing();

    /// <summary>Reads the stored bytes of a document.</summary>
    /// <param name="artifact">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bytes.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">When the file is gone.</exception>
    public Task<byte[]> ContentAsync(StatutoryArtifact artifact, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(artifact);
        return ContentCoreAsync(artifact, cancellationToken);
    }

    /// <summary>Gets the documents of a dossier, newest first.</summary>
    /// <param name="dossierId">The dossier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The documents.</returns>
    public async Task<IReadOnlyList<StatutoryArtifactDto>> ArtifactsAsync(Guid dossierId, CancellationToken cancellationToken)
    {
        var stored = await artifacts.ListAsync(a => a.DossierId == dossierId, cancellationToken).ConfigureAwait(false);
        return mapper.Map<List<StatutoryArtifactDto>>(
            stored.OrderByDescending(a => a.CreatedAt).ThenByDescending(a => a.Id).ToList());
    }

    private async Task<byte[]> ContentCoreAsync(StatutoryArtifact artifact, CancellationToken cancellationToken) =>
        await files.ReadAsync(artifact.StoragePath, cancellationToken).ConfigureAwait(false)
        ?? throw StatutoryErrors.ArtifactMissing();

    private async Task<StatutoryArtifact> StoreCoreAsync(StatutoryDossier dossier, string kind, string fileName, string mimeType, byte[] content, CancellationToken cancellationToken)
    {
        var artifact = new StatutoryArtifact
        {
            DossierId = dossier.Id,
            Kind = kind,
            FileName = fileName,
            MimeType = mimeType,
            SizeBytes = content.LongLength,
            Sha256 = ArtifactVerifier.Hash(content),
        };
        artifact.StoragePath = $"{dossier.TenantId:N}/{dossier.Id:N}/{artifact.Id:N}-{fileName}";
        await files.SaveAsync(artifact.StoragePath, content, cancellationToken).ConfigureAwait(false);
        await artifacts.AddAsync(artifact, cancellationToken).ConfigureAwait(false);
        return artifact;
    }
}
